using System.Text.Json;
using System.Text.Json.Nodes;

namespace DorkRP.Bridge;

// What the game sends and gets back. SteamIds are text, because some JSON readers drop the last digits of numbers that long.

/// <param name="Server">This server's own name. A newer server with the same name takes over from an older one.</param>
/// <param name="Session">Made up by the game each time it starts.</param>
/// <param name="Previous">The session that left <paramref name="Unsaved"/> behind.</param>
/// <param name="Later">How the paths of big documents start. Only their names are given, and the game asks for one when it needs it.</param>
public sealed record OpenRequest( string Server, string Session, string Previous = null, SaveRequest Unsaved = null, string[] Later = null );

/// <param name="Status">"ok", "import" when the database is empty and the game should send its files, or "busy" while another server does that.</param>
/// <param name="Recovered">Whether <see cref="OpenRequest.Unsaved"/> was used.</param>
/// <param name="Later">The paths of the documents that are there, but left out.</param>
public sealed record OpenAnswer( string Status, long Revision = 0, Dictionary<string, string> Documents = null, bool Recovered = false, string[] Later = null );

/// <param name="Done">This was the last part.</param>
public sealed record ImportRequest( string Session, Dictionary<string, string> Documents = null, Dictionary<string, JsonObject> Players = null, bool Done = false );

public sealed record SessionRequest( string Session );
public sealed record PlayerRequest( string Session, string Player );

/// <param name="Status">"ok", or "busy" when they're playing on <paramref name="Server"/>.</param>
/// <param name="Record">Null for someone new.</param>
public sealed record PlayerAnswer( string Status, JsonObject Record = null, string Server = null );

/// <param name="Release">They left: another server may have them now.</param>
/// <param name="Credits">Ids of payments from elsewhere that <paramref name="Record"/> includes.</param>
public sealed record PlayerSave( string Player, JsonObject Record = null, bool Release = false, string[] Credits = null );

/// <summary>What changed in a document, so two servers changing different parts of one don't undo each other's work.</summary>
public sealed record DocumentSave( string Path, Change[] Set = null, string[][] Remove = null, bool Delete = false );
/// <param name="At">Property names from the top. Empty is the whole document.</param>
public sealed record Change( string[] At, JsonElement To );

/// <summary>Money for someone who isn't on the server that pays it.</summary>
/// <param name="Id">Made up by the game, so sending it twice doesn't pay twice.</param>
public sealed record Credit( string Id, string Player, long Amount, string Reason = null );

public sealed record SaveRequest( string Session, PlayerSave[] Players = null, DocumentSave[] Documents = null, Credit[] Credits = null );
/// <param name="Lost">Players whose record wasn't saved because this server doesn't have them any more.</param>
public sealed record SaveAnswer( string[] Lost );

/// <param name="Later">As in <see cref="OpenRequest"/>.</param>
public sealed record SyncRequest( string Session, long Since, string[] Later = null );
/// <param name="Documents">What changed since, null for what was deleted.</param>
/// <param name="Credits">For players who are on the server that asks.</param>
/// <param name="Later">What changed and was left out.</param>
public sealed record SyncAnswer( long Revision, Dictionary<string, string> Documents, Credit[] Credits, string[] Later = null );

public sealed record DocumentRequest( string Session, string Path );
/// <param name="Data">Null when there's no such document.</param>
public sealed record DocumentAnswer( string Data );

public sealed record ResetRequest( string Session, long Amount, string Path );
/// <param name="Busy">People on a server right now, who were left alone.</param>
public sealed record ResetAnswer( int Reset, int Busy );

public sealed record Done;

/// <summary>The request makes no sense.</summary>
public sealed class BadRequest( string message ) : Exception( message );
/// <summary>The session isn't the current one of its server.</summary>
public sealed class Replaced : Exception;
