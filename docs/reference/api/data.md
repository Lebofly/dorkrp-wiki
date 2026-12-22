---
icon: lucide/save
description: Saving things and showing them to players.
---

# Saved data and leaderboards

Saving things and showing them to players.

## PlayerData

*class*

Something an addon remembers about each player. It's saved, and every player has their own on their screen, also when they join late: The name is the folder the files go in, so start it with the name of your addon. Each player has a file there, by their SteamId.

**Values**

| | |
|---|---|
| <code>bool IsSecret</code> | Set it to keep it on the server: it isn't sent to the player it's about, and Mine is always empty for them. |
| <code>T Mine { get; }</code> | Any peer, never null. What's remembered about whoever sits at this computer. Empty until it has arrived. |
| <code>bool HasMine { get; }</code> | Any peer. False while Mine is still on its way. |
| <code>int Revision { get; }</code> | Any peer. Goes up when Mine changes, so a menu knows to draw itself again. |

**Methods**

| | |
|---|---|
| <code>PlayerData(string folder)</code> |  |
| <code>T Of(RpPlayer player)</code> | Host only, never null. On a player's own computer it's Mine for themselves, and an empty one for others. |
| <code>T Of(ulong steamId)</code> | Host only. Works for somebody who isn't here too: change it and call Changed right after. |
| <code>void Changed(RpPlayer player)</code> | Host only. Save it, and show them. |
| <code>void Changed(ulong steamId)</code> | Host only. Save it, and show them if they're here. |


## SharedData

*class*

One thing an addon remembers for the whole server, such as records. It's saved, and every player can see it.

**Values**

| | |
|---|---|
| <code>T Value { get; }</code> | Any peer, never null. The server's own to change, the players' to look at. Empty until it has arrived. |
| <code>bool HasValue { get; }</code> | Any peer. False while it's still on its way to this player. |
| <code>int Revision { get; }</code> | Any peer. Goes up when it changes. |

**Methods**

| | |
|---|---|
| <code>SharedData(string name)</code> | name is the file without .json. Start it with the name of your addon. |
| <code>void Changed()</code> | Host only. Save it, and show everybody who has looked at it. |


## MapData

*class*

Something an addon remembers for each map, such as where its things stand. Host only.

**Values**

| | |
|---|---|
| <code>string Map { get; }</code> | The map that's being played, like "thieves.rpdowntown3t". |
| <code>T Value { get; }</code> | Host only, never null. Another one after the map changed. |
| <code>bool IsNew { get; }</code> | Host only. Nothing was ever saved for this map and the game has nothing for it either, so it's time to put in what comes with your addon. Saved and emptied again isn't new. Do it where you read Value, or call Changed right after: what isn't saved can be gone the next time. |

**Methods**

| | |
|---|---|
| <code>MapData(string folder)</code> | Start folder with the name of your addon. Each map has a file in it. |
| <code>void Changed()</code> | Host only. Save it. |


## Leaderboards

*class* based on <code>GameObjectSystem&lt;Leaderboards&gt;</code>, <code>IRpEvents</code>

The best anybody did, with one line for each player, kept for good. Anything on the host can send a score in with Report, addons too: that's how fish get here. The board in the spawn hall is a LeaderboardSign, which has all of them.

**Values**

| | |
|---|---|
| <code>const string Fish</code> | <code>fish</code> |
| <code>const string Trade</code> | <code>stock&#95;trade</code> |
| <code>const string Loss</code> | <code>stock&#95;loss</code> |
| <code>static IReadOnlyList&lt;LeaderboardDef&gt; All { get; }</code> | Ours, and then those that addons added with Add, by name: addons don't always load in the same order. |
| <code>const int Shown</code> | How many go to everybody. One of the normal size has room for 8, a high one for more. <code>20</code> |

**Methods**

| | |
|---|---|
| <code>Leaderboards(Scene scene)</code> |  |
| <code>static LeaderboardDef Find(string id)</code> |  |
| <code>static IReadOnlyList&lt;LeaderboardLine&gt; Top(string board)</code> | The best on a board, best first. |
| <code>static bool IsFirst(string board, RpPlayer player)</code> | Any peer. They're number one on a board right now. |
| <code>static void Report(string board, RpPlayer player, double score, string value, string detail = "")</code> | Host only. Somebody did this well. It only counts when it's their best so far. |
| <code>static void Report(string board, ulong steamId, string name, double score, string value, string detail = "")</code> | Host only. The same for somebody who isn't here. |


## LeaderboardDef

*record*

One list of the city's bests: its name and picture on a board, the colour of its light, and what it says while it's empty.

**Values**

| | |
|---|---|
| <code>string Id { get; }</code> |  |
| <code>string Title { get; }</code> |  |
| <code>string Icon { get; }</code> |  |
| <code>Color Color { get; }</code> |  |
| <code>string Empty { get; }</code> |  |
| <code>string Champion { get; }</code> | What the flair of whoever is first says: "Master Angler". Null for "#1" and the title. |

**Methods**

| | |
|---|---|
| <code>LeaderboardDef(string Id, string Title, string Icon, Color Color, string Empty)</code> | One list of the city's bests: its name and picture on a board, the colour of its light, and what it says while it's empty. |


## LeaderboardLine

*class*

Somebody's best on one board.

**Values**

| | |
|---|---|
| <code>ulong SteamId</code> |  |
| <code>string Name</code> | Normally <code>""</code>. |
| <code>double Score</code> | Higher is better. Only for the order. |
| <code>string Value</code> | The score as people read it: "12.4 kg". Normally <code>""</code>. |
| <code>string Detail</code> | What it was for: "Salmon". Normally <code>""</code>. |


## Flairs

*class (static)*

Who has which flair.

**Methods**

| | |
|---|---|
| <code>IEnumerable&lt;FlairDef&gt; Of(RpPlayer player, FlairPlaces place)</code> | Any peer. What to show for them in a place, most important first. Never null. |
| <code>bool Has(RpPlayer player, string id)</code> | Any peer. They've earned it or were given it. |
| <code>int Hash(RpPlayer player)</code> | Changes when what's shown for them does. For a BuildHash. |
| <code>IEnumerable&lt;FlairDef&gt; Parse(string ids)</code> | Flairs by id, separated by spaces, as Flair has them. Ones that don't exist are left out. |
| <code>bool Give(RpPlayer player, string id)</code> | Host only. Theirs to keep, also after they leave, until it's taken away. False when there's no such flair or they were given it before. |
| <code>bool Take(RpPlayer player, string id)</code> | Host only. Take back one they were given. What they've earned stays. False when they weren't given it. |
| <code>void GiveCommand(CommandContext ctx)</code> |  |
| <code>void TakeCommand(CommandContext ctx)</code> |  |


## FlairDef

*record*

A small sign next to a player's name that says something about them. Register with Add from a [Content] method. Players have it while Has says so, or when they were given it with Give.

**Values**

| | |
|---|---|
| <code>string Id { get; }</code> | What's saved, so never change one. No spaces. |
| <code>string Name { get; }</code> | What it says: "Certified Dork". |
| <code>string Short { get; }</code> | What it says in the chat, where there's less room. Null for the name. |
| <code>string Icon { get; }</code> | Name of a Material Symbol, or null for none. |
| <code>bool IconOnly { get; }</code> | Just the icon, painted in its colour. Without this it's a small sign with the icon and the name on it. |
| <code>Color Color { get; }</code> | Normally <code>Color.White</code>. |
| <code>bool Shines { get; }</code> | A glint runs over it now and then. For the hard ones to get. |
| <code>string About { get; }</code> | What it's for. Shown after its name when the mouse is on it. Normally <code>""</code>. |
| <code>FlairPlaces Places { get; }</code> | Normally <code>FlairPlaces.All</code>. |
| <code>int SortOrder { get; }</code> | Lowest first. Only the first few of a player are shown. Normally <code>100</code>. |
| <code>Func&lt;RpPlayer, bool&gt; Has { get; }</code> | Any peer, a few times a second. True for who has earned it. Only use what every player can see. Null for one that's only given. |
