using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using DorkRP.Bridge;
using Npgsql;

// s&box games may only make web requests, so this sits between a DorkRP server and PostgreSQL. It keeps nothing
// itself: stop it, move it, or run one beside every game server. Settings are environment variables; see README.md.

var database = Environment.GetEnvironmentVariable( "DORKRP_DATABASE" );
var token = Environment.GetEnvironmentVariable( "DORKRP_TOKEN" );
var listen = Environment.GetEnvironmentVariable( "DORKRP_LISTEN" ) is { Length: > 0 } address ? address : "http://127.0.0.1:8080";

if ( string.IsNullOrWhiteSpace( database ) ) return Stop( "Set DORKRP_DATABASE, like: Host=localhost;Database=dorkrp;Username=dorkrp;Password=..." );
if ( token is not { Length: >= 24 } ) return Stop( "Set DORKRP_TOKEN to a secret of at least 24 characters. The game's database.json needs the same one." );

NpgsqlDataSource source;
try { source = NpgsqlDataSource.Create( database ); }
// Says what's wrong with it, not what it was: the password is in there.
catch ( Exception e ) when ( e is ArgumentException or FormatException ) { return Stop( $"DORKRP_DATABASE isn't right: {e.Message}" ); }

var builder = WebApplication.CreateBuilder( new WebApplicationOptions { ContentRootPath = AppContext.BaseDirectory } );
builder.WebHost.UseUrls( listen );
builder.WebHost.ConfigureKestrel( x => x.Limits.MaxRequestBodySize = 64 * 1024 * 1024 );
builder.Logging.SetMinimumLevel( LogLevel.Warning );
builder.Logging.AddFilter( "Npgsql", LogLevel.None );
builder.Logging.AddFilter( "DorkRP", LogLevel.Information );
builder.Services.AddSingleton( source );
builder.Services.AddSingleton<Store>();

var app = builder.Build();
var log = app.Services.GetRequiredService<ILoggerFactory>().CreateLogger( "DorkRP" );
var secret = SHA256.HashData( Encoding.UTF8.GetBytes( $"Bearer {token}" ) );

app.Use( async ( context, next ) =>
{
	var given = SHA256.HashData( Encoding.UTF8.GetBytes( context.Request.Headers.Authorization.ToString() ) );
	if ( !CryptographicOperations.FixedTimeEquals( given, secret ) )
	{
		await Answer( context, 401, "The token is wrong." );
		return;
	}

	try { await next( context ); }
	catch ( BadHttpRequestException e ) { await Answer( context, e.StatusCode, e.Message ); }
	catch ( BadRequest e ) { await Answer( context, 400, e.Message ); }
	catch ( Replaced ) { await Answer( context, 409, "Another server has started with this server's name." ); }
	catch ( OperationCanceledException ) when ( context.RequestAborted.IsCancellationRequested ) { }
	// The data itself was refused (classes 22 and 23), so trying again wouldn't help.
	catch ( PostgresException e ) when ( e.SqlState.StartsWith( "22" ) || e.SqlState.StartsWith( "23" ) )
	{
		log.LogError( "{Path} was refused by the database: {Message}", context.Request.Path, e.MessageText );
		await Answer( context, 400, e.MessageText );
	}
	// Text or JSON that's broken in itself, like half of an emoji. Sent again it would fail again, and hold up the rest.
	catch ( Exception e ) when ( e is JsonException or ArgumentException or InvalidOperationException or FormatException && e is not ObjectDisposedException )
	{
		log.LogError( "{Path} made no sense: {Message}", context.Request.Path, e.Message );
		await Answer( context, 400, "That can't be read." );
	}
	catch ( Exception e ) when ( e is NpgsqlException or TimeoutException )
	{
		log.LogError( "{Path} failed: {Message}", context.Request.Path, e.Message );
		await Answer( context, 503, "The database can't be reached, or had a problem." );
	}
} );

app.MapGet( "/health", async ( Store store, CancellationToken ct ) => { await store.Check( ct ); return new Done(); } );
app.MapPost( "/v1/open", ( OpenRequest x, Store store, CancellationToken ct ) => store.Open( x, ct ) );
app.MapPost( "/v1/import", ( ImportRequest x, Store store, CancellationToken ct ) => store.Import( x, ct ) );
app.MapPost( "/v1/claim", ( PlayerRequest x, Store store, CancellationToken ct ) => store.Claim( x, ct ) );
app.MapPost( "/v1/player", ( PlayerRequest x, Store store, CancellationToken ct ) => store.Read( x, ct ) );
app.MapPost( "/v1/save", ( SaveRequest x, Store store, CancellationToken ct ) => store.Save( x, ct ) );
app.MapPost( "/v1/document", ( DocumentRequest x, Store store, CancellationToken ct ) => store.Document( x, ct ) );
app.MapPost( "/v1/sync", ( SyncRequest x, Store store, CancellationToken ct ) => store.Sync( x, ct ) );
app.MapPost( "/v1/reset-money", ( ResetRequest x, Store store, CancellationToken ct ) => store.ResetMoney( x, ct ) );
app.MapPost( "/v1/close", ( SessionRequest x, Store store, CancellationToken ct ) => store.Close( x, ct ) );

if ( listen.Split( ';' ).Any( x => !IsLocal( x ) ) )
	log.LogWarning( "Listening on {Listen}, which other machines may reach. What's sent isn't encrypted: use a private network, or HTTPS in front.", listen );

try { await app.StartAsync(); }
catch ( IOException e ) { return Stop( $"Can't listen on {listen}: {e.Message}" ); }

log.LogInformation( "Listening on {Listen}", listen );
try
{
	await app.Services.GetRequiredService<Store>().Check( CancellationToken.None );
	log.LogInformation( "The database is ready" );
}
// Not a reason to stop: it may still be starting, and every request tries again.
catch ( Exception e ) when ( e is NpgsqlException or TimeoutException ) { log.LogError( "The database can't be used yet: {Message}", e.Message ); }
await app.WaitForShutdownAsync();
return 0;

static int Stop( string why )
{
	Console.Error.WriteLine( why );
	return 1;
}

static bool IsLocal( string url ) =>
	Uri.TryCreate( url, UriKind.Absolute, out var uri ) && (uri.Host == "localhost" || IPAddress.TryParse( uri.Host.Trim( '[', ']' ), out var ip ) && IPAddress.IsLoopback( ip ));

static async Task Answer( HttpContext context, int status, string error )
{
	if ( context.Response.HasStarted ) return;
	context.Response.StatusCode = status;
	await context.Response.WriteAsJsonAsync( new { error } );
}
