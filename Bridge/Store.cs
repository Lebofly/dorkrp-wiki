using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using Npgsql;
using NpgsqlTypes;

namespace DorkRP.Bridge;

/// <summary>
/// The tables, and everything that's done with them. Any number of servers can share one database: they all have the
/// same players and settings. A player belongs to one server at a time, which is what stops money being doubled by
/// hopping between two. Every method is one transaction.
/// </summary>
public sealed class Store( NpgsqlDataSource source )
{
	/// <summary>Whether server s is running. One that hasn't been heard from for this long no longer keeps its players to itself.</summary>
	const string Alive = "s.seen_at > now() - interval '60 seconds'";
	const long MaxMoney = int.MaxValue;
	const int MaxName = 200;

	const string Tables = """
		CREATE TABLE IF NOT EXISTS dorkrp_meta (key text PRIMARY KEY, value bigint NOT NULL, note text);
		CREATE TABLE IF NOT EXISTS dorkrp_servers (
			name text PRIMARY KEY,
			session text NOT NULL UNIQUE,
			seen_at timestamptz NOT NULL DEFAULT now());
		CREATE TABLE IF NOT EXISTS dorkrp_players (
			steam_id bigint PRIMARY KEY,
			name text,
			money bigint NOT NULL DEFAULT 0,
			rank text,
			playtime double precision NOT NULL DEFAULT 0,
			last_seen timestamptz,
			extra json);
		CREATE TABLE IF NOT EXISTS dorkrp_locks (
			steam_id bigint PRIMARY KEY,
			session text NOT NULL,
			since timestamptz NOT NULL DEFAULT now());
		CREATE INDEX IF NOT EXISTS dorkrp_locks_session ON dorkrp_locks (session);
		CREATE TABLE IF NOT EXISTS dorkrp_documents (
			path text PRIMARY KEY,
			data json,
			revision bigint NOT NULL,
			updated_at timestamptz NOT NULL DEFAULT now());
		CREATE INDEX IF NOT EXISTS dorkrp_documents_revision ON dorkrp_documents (revision);
		CREATE TABLE IF NOT EXISTS dorkrp_credits (
			id text PRIMARY KEY,
			steam_id bigint NOT NULL,
			amount bigint NOT NULL,
			reason text,
			made_at timestamptz NOT NULL DEFAULT now(),
			used_at timestamptz);
		CREATE INDEX IF NOT EXISTS dorkrp_credits_waiting ON dorkrp_credits (steam_id) WHERE used_at IS NULL;
		INSERT INTO dorkrp_meta VALUES ('revision', 0), ('imported', 0), ('version', 1) ON CONFLICT DO NOTHING;
		""";

	readonly SemaphoreSlim _making = new( 1 );
	volatile bool _made;

	// Servers -------------------------------------------------------------------------------------

	public Task Check( CancellationToken ct ) => Run( ct, async db => await db.Value<int>( "SELECT 1" ) );

	public Task<OpenAnswer> Open( OpenRequest x, CancellationToken ct ) => Run( ct, async db =>
	{
		Named( x.Server, "server" );
		Named( x.Session, "session" );

		await db.Do( "SELECT pg_advisory_xact_lock(723001)" );
		var old = await db.Value<string>( "SELECT session FROM dorkrp_servers WHERE name = $1", x.Server );
		await db.Do( """
			INSERT INTO dorkrp_servers (name, session) VALUES ($1, $2)
			ON CONFLICT (name) DO UPDATE SET session = EXCLUDED.session, seen_at = now()
			""", x.Server, x.Session );

		// Only what the last one to have this name left behind. Anything older has been played over since.
		var recovered = x.Unsaved is not null && old is not null && old == x.Previous;
		if ( recovered )
		{
			await db.Do( "UPDATE dorkrp_locks SET session = $1 WHERE session = $2", x.Session, old );
			await Write( db, x.Unsaved with { Session = x.Session } );
		}
		// It has just started, so nobody is on it.
		await db.Do( "DELETE FROM dorkrp_locks WHERE session = $1 OR session = $2", x.Session, old ?? "" );

		if ( await db.Value<long>( "SELECT value FROM dorkrp_meta WHERE key = 'imported' FOR UPDATE" ) == 0 )
		{
			var importer = await db.Value<string>( $"SELECT m.note FROM dorkrp_meta m JOIN dorkrp_servers s ON s.session = m.note WHERE m.key = 'imported' AND {Alive}" );
			if ( importer is not null && importer != x.Session ) return new OpenAnswer( "busy" );
			await db.Do( "UPDATE dorkrp_meta SET note = $1 WHERE key = 'imported'", x.Session );
			return new OpenAnswer( "import" );
		}

		await db.Do( "DELETE FROM dorkrp_credits WHERE used_at < now() - interval '7 days'" );
		await db.Do( "DELETE FROM dorkrp_documents WHERE data IS NULL AND updated_at < now() - interval '1 day'" );

		// The revision first: a change made after it comes again with the next sync, which does no harm.
		var revision = await Revision( db );
		var (documents, later) = await Changed( db, -1, x.Later );
		return new OpenAnswer( "ok", revision, documents, recovered, later );
	} );

	/// <summary>
	/// The documents that changed after a revision, null for what was deleted, and the paths of those that are only read when
	/// they're asked for. From -1 it's all there are, and nothing about deleted ones.
	/// </summary>
	static async Task<(Dictionary<string, string> Documents, string[] Later)> Changed( Db db, long since, string[] starts )
	{
		var documents = new Dictionary<string, string>();
		var later = new List<string>();
		// The text of a big one isn't even read.
		await db.Each( """
			SELECT path, CASE WHEN is_later THEN NULL ELSE data::text END, is_later FROM (
				SELECT path, data, data IS NOT NULL AND EXISTS (SELECT 1 FROM unnest($2::text[]) s WHERE starts_with(path, s)) AS is_later
				FROM dorkrp_documents WHERE revision > $1 AND ($1 >= 0 OR data IS NOT NULL)) d
			""", row =>
		{
			var path = row.GetString( 0 );
			if ( row.GetBoolean( 2 ) ) later.Add( path );
			else documents[path] = row.IsDBNull( 1 ) ? null : row.GetString( 1 );
		}, since, (starts ?? []).Where( s => !string.IsNullOrEmpty( s ) ).ToArray() );
		return (documents, [.. later]);
	}

	/// <summary>One document, for those that are left out at the start.</summary>
	public Task<DocumentAnswer> Document( DocumentRequest x, CancellationToken ct ) => Run( ct, async db =>
	{
		await Touch( db, x.Session );
		return new DocumentAnswer( await db.Value<string>( "SELECT data::text FROM dorkrp_documents WHERE path = $1", Named( x.Path, "path" ) ) );
	} );

	/// <summary>A server's own files going into an empty database.</summary>
	public Task<Done> Import( ImportRequest x, CancellationToken ct ) => Run( ct, async db =>
	{
		await Touch( db, x.Session );
		// Not ours when the answer to the last part got lost on the way: then it's all in already.
		if ( await db.Value<string>( "SELECT note FROM dorkrp_meta WHERE key = 'imported' AND value = 0 FOR UPDATE" ) != x.Session ) return new Done();

		foreach ( var (id, record) in x.Players ?? new() ) await Put( db, Id( id ), record );
		if ( x.Documents is { Count: > 0 } )
		{
			var revision = await NextRevision( db );
			foreach ( var (path, json) in x.Documents ) await Put( db, Named( path, "path" ), Valid( json ), revision );
		}
		if ( x.Done ) await db.Do( "UPDATE dorkrp_meta SET value = 1, note = NULL WHERE key = 'imported'" );
		return new Done();
	} );

	public Task<Done> Close( SessionRequest x, CancellationToken ct ) => Run( ct, async db =>
	{
		await Touch( db, x.Session );
		await db.Do( "DELETE FROM dorkrp_locks WHERE session = $1", x.Session );
		return new Done();
	} );

	/// <summary>What other servers did since.</summary>
	public Task<SyncAnswer> Sync( SyncRequest x, CancellationToken ct ) => Run( ct, async db =>
	{
		await Touch( db, x.Session );

		var revision = await Revision( db );
		var (documents, later) = revision != x.Since ? await Changed( db, x.Since, x.Later ) : (new(), []);

		var credits = new List<Credit>();
		await db.Each( """
			SELECT c.id, c.steam_id, c.amount, c.reason FROM dorkrp_credits c JOIN dorkrp_locks l USING (steam_id)
			WHERE c.used_at IS NULL AND l.session = $1 ORDER BY c.made_at
			""", row => credits.Add( new Credit( row.GetString( 0 ), row.GetInt64( 1 ).ToString(), row.GetInt64( 2 ), row.IsDBNull( 3 ) ? null : row.GetString( 3 ) ) ), x.Session );
		return new SyncAnswer( revision, documents, [.. credits], later );
	} );

	// Players -------------------------------------------------------------------------------------

	/// <summary>Someone joins: make them this server's, if they aren't on another, and read their record.</summary>
	public Task<PlayerAnswer> Claim( PlayerRequest x, CancellationToken ct ) => Run( ct, async db =>
	{
		await Touch( db, x.Session );
		var id = Id( x.Player );
		var got = await db.Value<long>( $"""
			INSERT INTO dorkrp_locks AS l (steam_id, session) VALUES ($1, $2)
			ON CONFLICT (steam_id) DO UPDATE SET session = EXCLUDED.session, since = now()
			WHERE l.session = EXCLUDED.session
			OR NOT EXISTS (SELECT 1 FROM dorkrp_servers s WHERE s.session = l.session AND {Alive})
			RETURNING steam_id
			""", id, x.Session );
		if ( got == 0 )
			return new PlayerAnswer( "busy", Server: await db.Value<string>( "SELECT s.name FROM dorkrp_locks l JOIN dorkrp_servers s USING (session) WHERE l.steam_id = $1", id ) );

		// What they were paid while away.
		await db.Do( $"""
			WITH used AS (UPDATE dorkrp_credits SET used_at = now() WHERE steam_id = $1 AND used_at IS NULL RETURNING amount)
			UPDATE dorkrp_players SET money = LEAST(money + (SELECT COALESCE(sum(amount), 0) FROM used), {MaxMoney})
			WHERE steam_id = $1 AND EXISTS (SELECT 1 FROM used)
			""", id );
		return new PlayerAnswer( "ok", await Get( db, id ) );
	} );

	/// <summary>Anyone's record, as it was last saved, wherever they are.</summary>
	public Task<PlayerAnswer> Read( PlayerRequest x, CancellationToken ct ) => Run( ct, async db =>
	{
		await Touch( db, x.Session );
		var id = Id( x.Player );
		var record = await Get( db, id );
		if ( record is not null )
			record["Money"] = Math.Min( MaxMoney, (long)record["Money"] + await db.Value<long>( "SELECT COALESCE(sum(amount), 0)::bigint FROM dorkrp_credits WHERE steam_id = $1 AND used_at IS NULL", id ) );
		return new PlayerAnswer( "ok", record );
	} );

	public Task<SaveAnswer> Save( SaveRequest x, CancellationToken ct ) => Run( ct, async db =>
	{
		await Touch( db, x.Session );
		return new SaveAnswer( await Write( db, x ) );
	} );

	/// <summary>Everyone who isn't playing somewhere. What they had is kept as a document.</summary>
	public Task<ResetAnswer> ResetMoney( ResetRequest x, CancellationToken ct ) => Run( ct, async db =>
	{
		await Touch( db, x.Session );
		Named( x.Path, "path" );
		if ( x.Amount is < 0 or > MaxMoney ) throw new BadRequest( "That amount can't be used." );

		const string Away = $"NOT EXISTS (SELECT 1 FROM dorkrp_locks l JOIN dorkrp_servers s USING (session) WHERE l.steam_id = p.steam_id AND {Alive})";
		var busy = (int)await db.Value<long>( $"SELECT count(*) FROM dorkrp_players p WHERE NOT ({Away})" );
		// Asked twice because the first answer got lost: what they had before is already written down.
		if ( await db.Value<bool>( "SELECT EXISTS (SELECT 1 FROM dorkrp_documents WHERE path = $1)", x.Path ) ) return new ResetAnswer( 0, busy );

		await db.Do( $"UPDATE dorkrp_credits c SET used_at = now() FROM dorkrp_players p WHERE c.steam_id = p.steam_id AND c.used_at IS NULL AND {Away}" );
		var before = new JsonObject();
		await db.Each( $"""
			WITH old AS (SELECT p.steam_id, p.money FROM dorkrp_players p WHERE {Away} ORDER BY p.steam_id FOR UPDATE)
			UPDATE dorkrp_players p SET money = $1 FROM old WHERE old.steam_id = p.steam_id RETURNING p.steam_id, old.money
			""", row => before[row.GetInt64( 0 ).ToString()] = row.GetInt64( 1 ), x.Amount );
		await Put( db, x.Path, before.ToJsonString(), await NextRevision( db ) );
		return new ResetAnswer( before.Count, busy );
	} );

	/// <summary>Returns the players that aren't this session's any more. Those are left as they are.</summary>
	static async Task<string[]> Write( Db db, SaveRequest x )
	{
		var lost = new List<string>();

		// Always in the same order, so two servers never wait for each other.
		foreach ( var save in (x.Players ?? []).OrderBy( p => Id( p.Player ) ) )
		{
			var id = Id( save.Player );
			if ( !await db.Value<bool>( "SELECT true FROM dorkrp_locks WHERE steam_id = $1 AND session = $2 FOR UPDATE", id, x.Session ) ) { lost.Add( save.Player ); continue; }

			if ( save.Record is not null ) await Put( db, id, save.Record );
			if ( save.Credits is { Length: > 0 } ) await db.Do( "UPDATE dorkrp_credits SET used_at = now() WHERE steam_id = $1 AND id = ANY($2) AND used_at IS NULL", id, save.Credits );
			if ( save.Release ) await db.Do( "DELETE FROM dorkrp_locks WHERE steam_id = $1", id );
		}

		foreach ( var credit in x.Credits ?? [] )
		{
			if ( credit.Amount is <= 0 or > MaxMoney ) throw new BadRequest( "That amount can't be paid." );
			// Nobody who has never played here.
			await db.Do( """
				INSERT INTO dorkrp_credits (id, steam_id, amount, reason)
				SELECT $1, steam_id, $3, $4::text FROM dorkrp_players WHERE steam_id = $2 ON CONFLICT DO NOTHING
				""", Named( credit.Id, "credit" ), Id( credit.Player ), credit.Amount, Clean( credit.Reason ) );
		}

		if ( x.Documents is { Length: > 0 } )
		{
			// This also makes other servers wait, so nobody reads a document that's about to change.
			var revision = await NextRevision( db );
			foreach ( var save in x.Documents )
			{
				var path = Named( save.Path, "path" );
				var old = await db.Value<string>( "SELECT data::text FROM dorkrp_documents WHERE path = $1", path );
				var now = Documents.Apply( old, save );
				if ( now != old ) await Put( db, path, now, revision );
			}
		}
		return [.. lost];
	}

	// Rows ----------------------------------------------------------------------------------------

	static readonly string[] Columns = ["Name", "Money", "Rank", "Playtime", "LastSeen"];

	/// <summary>A record becomes a row. What has no column of its own goes in extra, so the game can add to it freely.</summary>
	static async Task Put( Db db, long id, JsonObject record )
	{
		if ( record is null ) throw new BadRequest( "A player without a record." );
		var extra = new JsonObject();
		foreach ( var (key, value) in record ) if ( !Columns.Contains( key ) ) extra[key] = value?.DeepClone();

		DateTime? seen = DateTime.TryParse( record["LastSeen"]?.ToString(), CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out var time ) && time.Year > 1970 ? time : null;
		await db.Do( """
			INSERT INTO dorkrp_players (steam_id, name, money, rank, playtime, last_seen, extra) VALUES ($1, $2, $3, $4, $5, $6, $7)
			ON CONFLICT (steam_id) DO UPDATE SET name = EXCLUDED.name, money = EXCLUDED.money, rank = EXCLUDED.rank,
				playtime = EXCLUDED.playtime, last_seen = EXCLUDED.last_seen, extra = EXCLUDED.extra
			""", id, Clean( record["Name"]?.ToString() ), (long)Math.Clamp( Number( record["Money"] ), 0, MaxMoney ), Clean( record["Rank"]?.ToString() ),
			Math.Max( 0, Number( record["Playtime"] ) ), seen, new Json( extra.Count > 0 ? extra.ToJsonString() : null ) );
	}

	static async Task<JsonObject> Get( Db db, long id )
	{
		JsonObject record = null;
		await db.Each( "SELECT name, money, rank, playtime, last_seen, extra::text FROM dorkrp_players WHERE steam_id = $1 FOR UPDATE", row =>
		{
			record = row.IsDBNull( 5 ) ? new JsonObject() : JsonNode.Parse( row.GetString( 5 ) ) as JsonObject ?? new JsonObject();
			record["Name"] = row.IsDBNull( 0 ) ? null : row.GetString( 0 );
			record["Money"] = Math.Clamp( row.GetInt64( 1 ), 0, MaxMoney );
			if ( !row.IsDBNull( 2 ) ) record["Rank"] = int.TryParse( row.GetString( 2 ), out var number ) ? number : row.GetString( 2 );
			record["Playtime"] = double.IsFinite( row.GetDouble( 3 ) ) ? row.GetDouble( 3 ) : 0;
			if ( !row.IsDBNull( 4 ) ) record["LastSeen"] = row.GetDateTime( 4 );
		}, id );
		return record;
	}

	static Task Put( Db db, string path, string json, long revision ) => db.Do( """
		INSERT INTO dorkrp_documents (path, data, revision) VALUES ($1, $2, $3)
		ON CONFLICT (path) DO UPDATE SET data = EXCLUDED.data, revision = EXCLUDED.revision, updated_at = now()
		""", path, new Json( json ), revision );

	static Task<long> Revision( Db db ) => db.Value<long>( "SELECT value FROM dorkrp_meta WHERE key = 'revision'" );
	/// <summary>Holds everyone else who wants one until this transaction is over, so changes become visible in order.</summary>
	static Task<long> NextRevision( Db db ) => db.Value<long>( "UPDATE dorkrp_meta SET value = value + 1 WHERE key = 'revision' RETURNING value" );

	/// <summary>The session is alive. Throws when it's no longer the one its server uses.</summary>
	static async Task Touch( Db db, string session )
	{
		Named( session, "session" );
		if ( await db.Value<string>( "UPDATE dorkrp_servers SET seen_at = now() WHERE session = $1 RETURNING name", session ) is null ) throw new Replaced();
	}

	// Checking ------------------------------------------------------------------------------------

	static long Id( string text ) => long.TryParse( text, NumberStyles.None, CultureInfo.InvariantCulture, out var id ) && id > 0 ? id : throw new BadRequest( "That isn't a SteamId." );

	static string Named( string text, string what ) =>
		text is { Length: > 0 and <= MaxName } && !text.Any( char.IsControl ) ? text : throw new BadRequest( $"That isn't a {what}." );

	static string Valid( string json )
	{
		try { using var _ = JsonDocument.Parse( json ?? "" ); return json; }
		catch ( JsonException ) { throw new BadRequest( "A document isn't JSON." ); }
	}

	/// <summary>PostgreSQL can't hold a zero character in text.</summary>
	static string Clean( string text ) => text?.Replace( "\0", "" );

	static double Number( JsonNode node ) => double.TryParse( node?.ToString(), NumberStyles.Float, CultureInfo.InvariantCulture, out var number ) && double.IsFinite( number ) ? number : 0;

	// Database ------------------------------------------------------------------------------------

	async Task<T> Run<T>( CancellationToken ct, Func<Db, Task<T>> work )
	{
		await Make( ct );
		await using var connection = await source.OpenConnectionAsync( ct );
		await using var transaction = await connection.BeginTransactionAsync( ct );
		var result = await work( new Db( connection, transaction, ct ) );
		await transaction.CommitAsync( ct );
		return result;
	}

	async Task Make( CancellationToken ct )
	{
		if ( _made ) return;
		await _making.WaitAsync( ct );
		try
		{
			if ( _made ) return;
			await using var connection = await source.OpenConnectionAsync( ct );
			await using var transaction = await connection.BeginTransactionAsync( ct );
			var db = new Db( connection, transaction, ct );
			// Two bridges may start together, and IF NOT EXISTS alone doesn't survive that.
			await db.Do( "SELECT pg_advisory_xact_lock(723000)" );
			await db.Do( Tables );
			await transaction.CommitAsync( ct );
			_made = true;
		}
		finally { _making.Release(); }
	}

	/// <summary>Text for a json column.</summary>
	readonly record struct Json( string Text );

	sealed class Db( NpgsqlConnection connection, NpgsqlTransaction transaction, CancellationToken ct )
	{
		NpgsqlCommand Command( string sql, object[] values )
		{
			var command = new NpgsqlCommand( sql, connection, transaction );
			foreach ( var value in values )
				command.Parameters.Add( value switch
				{
					Json json => new NpgsqlParameter { Value = (object)json.Text ?? DBNull.Value, NpgsqlDbType = NpgsqlDbType.Json },
					DateTime time => new NpgsqlParameter { Value = time, NpgsqlDbType = NpgsqlDbType.TimestampTz },
					null => new NpgsqlParameter { Value = DBNull.Value },
					_ => new NpgsqlParameter { Value = value },
				} );
			return command;
		}

		public async Task Do( string sql, params object[] values )
		{
			await using var command = Command( sql, values );
			await command.ExecuteNonQueryAsync( ct );
		}

		/// <summary>The first column of the first row, or default.</summary>
		public async Task<T> Value<T>( string sql, params object[] values )
		{
			await using var command = Command( sql, values );
			return await command.ExecuteScalarAsync( ct ) is { } value and not DBNull ? (T)value : default;
		}

		public async Task Each( string sql, Action<NpgsqlDataReader> row, params object[] values )
		{
			await using var command = Command( sql, values );
			await using var reader = await command.ExecuteReaderAsync( ct );
			while ( await reader.ReadAsync( ct ) ) row( reader );
		}
	}
}
