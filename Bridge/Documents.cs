using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace DorkRP.Bridge;

/// <summary>Puts a game's changes into a document.</summary>
public static class Documents
{
	static readonly JsonSerializerOptions Plain = new() { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

	/// <summary>The document with the changes in it, null when it's deleted. Doing it twice is the same as once.</summary>
	public static string Apply( string json, DocumentSave save )
	{
		if ( save.Delete ) return null;
		var root = json is null ? null : JsonNode.Parse( json );

		foreach ( var at in save.Remove ?? [] )
		{
			if ( at is not { Length: > 0 } ) throw new BadRequest( "A removal has to say what." );
			var node = root;
			foreach ( var name in at[..^1] ) node = (node as JsonObject)?[name];
			(node as JsonObject)?.Remove( at[^1] );
		}

		foreach ( var (at, to) in save.Set ?? [] )
		{
			if ( at is null ) throw new BadRequest( "A change has to say where." );
			var value = to.ValueKind == JsonValueKind.Undefined ? null : JsonNode.Parse( to.GetRawText() );
			if ( at.Length == 0 ) { root = value; continue; }

			if ( root is not JsonObject node ) root = node = new JsonObject();
			foreach ( var name in at[..^1] )
			{
				// Another server removed what this is in: put it back around the change.
				if ( node[name] is not JsonObject child ) node[name] = child = new JsonObject();
				node = child;
			}
			node[at[^1]] = value;
		}

		// A new one with nothing in it.
		if ( json is null && save.Set is not { Length: > 0 } ) root = new JsonObject();
		return root is null ? "null" : root.ToJsonString( Plain );
	}
}
