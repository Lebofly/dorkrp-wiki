---
icon: lucide/message-circle
description: Telling players something, asking them something, and writing it down.
---

# Messages, votes and logs

Telling players something, asking them something, and writing it down.

## Notify

*class (static)*

Host to client messages. Call the plain methods on the host; the UI subscribes to the events.

**Methods**

| | |
|---|---|
| <code>void To(RpPlayer player, string text, NotifyKind kind = Info, float duration = 5)</code> |  |
| <code>void Error(RpPlayer player, string text)</code> |  |
| <code>void All(string text, NotifyKind kind = Info, float duration = 5)</code> |  |
| <code>void Where(Func&lt;RpPlayer, bool&gt; filter, string text, NotifyKind kind = Info, float duration = 5)</code> |  |
| <code>void Chat(RpPlayer player, ChatLine line)</code> |  |
| <code>void Chat(IEnumerable&lt;RpPlayer&gt; players, ChatLine line)</code> |  |
| <code>void ChatAll(ChatLine line)</code> |  |
| <code>void BannerAll(string title, string text, float seconds = 8, BannerKind kind = Server, ulong subject = 0, string issuer = "")</code> |  |
| <code>void Banner(RpPlayer player, string title, string text, float seconds = 8)</code> |  |

**Events**

| | |
|---|---|
| <code>Action&lt;ToastMessage&gt; OnToast</code> | Raised on the receiving client. The UI shows a toast. |
| <code>Action&lt;ChatLine&gt; OnChat</code> | Raised on the receiving client. The UI adds a chat line. |
| <code>Action&lt;string, string, float&gt; OnBanner</code> | Raised on the receiving client. Big centred announcement (title, text, seconds). |


## NotifyKind

*enum*

Values: <code>Info</code>, <code>Success</code>, <code>Error</code>, <code>Warning</code>, <code>Money</code>, <code>Purchase</code>

## BannerKind

*enum*

Values: <code>Server</code>, <code>Government</code>, <code>Lockdown</code>, <code>AllClear</code>, <code>Wanted</code>, <code>Warrant</code>, <code>Restart</code>, <code>Emergency</code>

## ToastMessage

*record*

**Values**

| | |
|---|---|
| <code>string Text { get; }</code> |  |
| <code>NotifyKind Kind { get; }</code> |  |
| <code>float Duration { get; }</code> |  |

**Methods**

| | |
|---|---|
| <code>ToastMessage(string Text, NotifyKind Kind, float Duration)</code> |  |


## ChatLine

*record*

One chat line. Prefix is already formatted ("(OOC) Sam", "[Advert] Sam"); both colours are "#rrggbb".

**Values**

| | |
|---|---|
| <code>string Prefix { get; }</code> |  |
| <code>string PrefixColor { get; }</code> |  |
| <code>string Text { get; }</code> |  |
| <code>string TextColor { get; }</code> |  |
| <code>ulong Player { get; }</code> | SteamId of whoever the line names, for their picture and the menu on their name. 0 when it's nobody, or when it shouldn't say who. |
| <code>string Flair { get; }</code> | Ids of flairs to show on this one line, separated by spaces, on top of what the player has. Also works on a line by nobody. |

**Methods**

| | |
|---|---|
| <code>ChatLine(string Prefix, string PrefixColor, string Text, string TextColor)</code> | One chat line. Prefix is already formatted ("(OOC) Sam", "[Advert] Sam"); both colours are "#rrggbb". |


## RpChat

*class (static)*

Host side chat delivery: who hears what, in which colours. Everything players write goes through Clean.

**Values**

| | |
|---|---|
| <code>const string White</code> | <code>#eceff3</code> |
| <code>const string Quiet</code> | <code>#98a3b0</code> |
| <code>const string Notice</code> | Adverts, announcements and news. <code>#91b4ff</code> |
| <code>const string Gold</code> | <code>#91b4ff</code> |
| <code>const string Red</code> | <code>#d9534f</code> |
| <code>const string Dead</code> | <code>#ffc8c8</code> |
| <code>const string RadioGrey</code> | <code>#b4b4b4</code> |

**Methods**

| | |
|---|---|
| <code>string JobColor(RpPlayer player)</code> |  |
| <code>string Clean(string text, int max = 300, bool keepLines = false)</code> | One line of plain text: no control or invisible characters, no line breaks, at most max long. |
| <code>bool Ready(RpPlayer player, string key, float seconds)</code> | A cooldown that tells the player about it, unlike the one on [Command]. True starts the cooldown. |
| <code>IEnumerable&lt;RpPlayer&gt; Near(RpPlayer from, float distance)</code> | Everyone within a distance of the speaker, the speaker included. |
| <code>void Send(IEnumerable&lt;RpPlayer&gt; to, ChatLine line)</code> |  |
| <code>void Say(RpPlayer from, string text, float? distance = null)</code> | Host only. Local speech in the player's job colour. |
| <code>void Act(RpPlayer from, string text, float? distance = null)</code> | Host only. "Sam shrugs", heard nearby. |


## Votes

*class* based on <code>GameObjectSystem&lt;Votes&gt;</code>, <code>IRpEvents</code>

Ballots run by the host. The people who may vote are fixed when it starts. It ends when time is up or everyone still here has answered.

**Values**

| | |
|---|---|
| <code>static IReadOnlyList&lt;VoteInfo&gt; ActiveForLocal { get; }</code> | Votes the local player can answer right now, oldest first. For UI. |

**Methods**

| | |
|---|---|
| <code>Votes(Scene scene)</code> |  |
| <code>static Guid Start(string title, string text, float seconds, Func&lt;RpPlayer, bool&gt; voters, Action&lt;int, int&gt; done, RpPlayer subject = null, Action cancelled = null)</code> | Host only. Ask everyone matching voters. done gets the counts exactly once, unless the vote is cancelled (by an admin, or because subject left), which calls cancelled instead. With nobody to ask, done( 0, 0 ) runs before this returns. |
| <code>static Guid Ask(RpPlayer who, string title, string text, float seconds, Action&lt;bool&gt; done, RpPlayer subject = null)</code> | Host only. Ask one player. No answer, leaving and being cancelled all count as no. |
| <code>static void Cast(Guid id, bool yes)</code> | Answer as the local player. Call from UI. |
| <code>static bool Cancel(Guid id)</code> | Host only. Stop a vote without a result. |
| <code>static string CancelLast()</code> | Host only. Stop the newest public vote; private questions are left alone. Returns its title, or null. |
| <code>static void ForceCancelCommand(CommandContext ctx)</code> |  |


## VoteInfo

*record*

A vote or question waiting for the local player. IsQuestion means only this player was asked (a licence request, a job swap), so it reads better as accept / decline than yes / no.

**Values**

| | |
|---|---|
| <code>Guid Id { get; }</code> |  |
| <code>string Title { get; }</code> |  |
| <code>string Text { get; }</code> |  |
| <code>TimeUntil Ends { get; }</code> |  |
| <code>bool IsQuestion { get; }</code> |  |

**Methods**

| | |
|---|---|
| <code>VoteInfo(Guid Id, string Title, string Text, TimeUntil Ends, bool IsQuestion)</code> | A vote or question waiting for the local player. IsQuestion means only this player was asked (a licence request, a job swap), so it reads better as accept / decline than yes / no. |


## Emergency

*class (static)*

Calls for the police or a doctor, by /911 or the phone. Officers and medics get them on their phones too.

**Values**

| | |
|---|---|
| <code>const string PoliceCall</code> | <code>police</code> |
| <code>const string MedicCall</code> | <code>medic</code> |
| <code>IReadOnlyList&lt;HelpCall&gt; Calls { get; }</code> | On this client: the calls this player was sent, newest first. |

**Methods**

| | |
|---|---|
| <code>int OnDuty(string service)</code> | How many people can come. Works on any peer. |
| <code>void Request(string service, string text)</code> | Local player: call for help from the phone. |
| <code>void Send(RpPlayer from, string service, string text)</code> | Host: tell everyone who can answer, and the caller that it went through. |
| <code>void Alarm(string name, string text, Vector3 where)</code> | Host: an alarm went off somewhere, rather than someone calling. Tells every officer, in chat and on their phone, with the place. |


## HelpCall

*record*

A call for help, as those who can answer it see it.

**Values**

| | |
|---|---|
| <code>string Service { get; }</code> |  |
| <code>string Name { get; }</code> |  |
| <code>string Text { get; }</code> |  |
| <code>Vector3 Where { get; }</code> |  |
| <code>DateTime When { get; }</code> |  |

**Methods**

| | |
|---|---|
| <code>HelpCall(string Service, string Name, string Text, Vector3 Where, DateTime When)</code> | A call for help, as those who can answer it see it. |


## RpLog

*class (static)*

**Methods**

| | |
|---|---|
| <code>void Write(string category, string text)</code> | Host only. Writes to the console and the admin log. |


## Lang

*class (static)*

Translation, keyed by the English text, so the rest of the game writes plain English. Panels go through LangPass; text that's drawn some other way calls Show. Tables are data/lang/&lt;code&gt;.json in the game, then lang/&lt;code&gt;.json in the host's data folder on top.

**Values**

| | |
|---|---|
| <code>bool Active { get; }</code> | There's a table, so text is being translated. |
| <code>bool Listening { get; }</code> | Someone asked for a list of what's missing, so panels are read even without a table. |
| <code>int Version { get; }</code> | Changes when the language does. Put it in a BuildHash if a panel keeps translated text. |

**Methods**

| | |
|---|---|
| <code>string Show(string english)</code> | The text to put on screen. Hands back what it got when there's no translation. |
| <code>ChatLine Show(ChatLine line)</code> | A chat line. The tag ("(Shout)") is ours and what follows it is a name. The text is only ours when nobody is named, so what players write is never touched. |


## Hearing

*class (static)*

Who would hear what you're about to say. Works on every client, from the same rules the host uses to deliver it.

**Methods**

| | |
|---|---|
| <code>HearingResult Listeners(string typed)</code> | For the chat box: from what's typed so far, "/w ", "/y ", "//" and so on. |
| <code>HearingResult VoiceListeners()</code> | For the voice list, while talking. |
| <code>IEnumerable&lt;RpPlayer&gt; Listeners(RpPlayer player, HearingMode mode, GroupDef group = null, bool outOfCharacter = false)</code> | The players who'd hear this player, without themselves. Nobody when they can't speak. |
| <code>float DistanceOf(HearingMode mode)</code> |  |


## HearingMode

*enum*

Values: <code>None</code>, <code>Talk</code>, <code>Whisper</code>, <code>Yell</code>, <code>Group</code>, <code>Voice</code>, <code>Person</code>, <code>Everyone</code>

## HearingResult

*record*

Show: False when there's nothing to say about it. Everyone: The whole server. Names: Nearest first, without the speaker. Empty when nobody would hear.

**Values**

| | |
|---|---|
| <code>bool Show { get; }</code> |  |
| <code>bool Everyone { get; }</code> |  |
| <code>IReadOnlyList&lt;string&gt; Names { get; }</code> |  |

**Methods**

| | |
|---|---|
| <code>HearingResult(bool Show, bool Everyone, IReadOnlyList&lt;string&gt; Names)</code> | Show: False when there's nothing to say about it. Everyone: The whole server. Names: Nearest first, without the speaker. Empty when nobody would hear. |
