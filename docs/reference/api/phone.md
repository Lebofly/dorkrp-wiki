---
icon: lucide/smartphone
description: Apps and calls.
---

# The phone

Apps and calls.

## PhoneAppAttribute

*class* based on <code>Attribute</code>

Put on a PhoneApp to have it on the phone. The picture is phone/icons/{Icon}.svg on a tile that goes from one colour to the other.

**Values**

| | |
|---|---|
| <code>string Id { get; }</code> |  |
| <code>string Title { get; }</code> |  |
| <code>string Icon</code> |  |
| <code>string Top</code> | Normally <code>"#6d7483"</code>. |
| <code>string Bottom</code> | Normally <code>"#343944"</code>. |
| <code>string Ink</code> | Of the picture. Dark on light tiles. Normally <code>"white"</code>. |
| <code>int Order</code> | Normally <code>50</code>. |
| <code>bool Dock</code> | In the row at the bottom, which is always there. |
| <code>bool Hidden</code> | Not on the home screen: something else opens it. |
| <code>string Picture { get; }</code> |  |
| <code>bool IsGlyph { get; }</code> | There's no picture with that name, as in an addon, which can't bring one. Then it's the name of a Material icon. |

**Methods**

| | |
|---|---|
| <code>PhoneAppAttribute(string id, string title)</code> |  |


## PhonePage

*class* based on <code>PhoneApp</code>

An app on the phone that's made in code. Give it [PhoneApp( "myaddon", "My app", Icon = "local\_drink" )] : that's the name of a Material icon. See UiPart for what can be on it.

**You can override**

| | |
|---|---|
| <code>protected string Title { get; }</code> | At the top. The name of the app, unless you change it. |
| <code>protected void Build(UiPart page)</code> | What's on it now. Runs a few times a second while the app is open. |

**Methods**

| | |
|---|---|
| <code>protected PhonePage()</code> |  |
| <code>protected void Redraw()</code> | Draw it again now instead of in a moment. |


## PhoneApp

*class* based on <code>Panel</code>

An app on the phone: a razor panel that fills the screen below the status bar. Mark it with PhoneAppAttribute. It's made when the app opens and gone when it closes, so what should last is kept somewhere else. The screen is 360 wide and about 747 high, in the pixels stylesheets use.

**You can override**

| | |
|---|---|
| <code>void OnOpened()</code> | It's on screen now. Arg is set. |
| <code>bool OnBack()</code> | The back button: go back a page inside the app and return true, or false to leave it. |
| <code>bool OnKey(Vector2 step)</code> | An arrow key or Enter, before PhoneKeys moves the mark with it. True when the app did something with it: for what can't be pressed one thing at a time, like a video. step is zero for Enter. |
| <code>bool Fullscreen { get; }</code> | It covers the status bar as well: the camera. |

**Values**

| | |
|---|---|
| <code>string Arg { get; }</code> | What it was opened with. See Open. |
| <code>static protected bool IsUp { get; }</code> | The player has the phone up and can press things. |

**Methods**

| | |
|---|---|
| <code>protected PhoneApp()</code> |  |


## Phone

*class (static)*

This player's phone: which app is open, notifications and badges. Nothing here is networked. It stays as it was while the phone is put away; what's drawn (PhoneScreen) is made again each time it's taken out.

**Values**

| | |
|---|---|
| <code>IReadOnlyList&lt;(PhoneAppAttribute App, TypeDescription Type)&gt; Apps { get; }</code> | In order. |
| <code>string Current { get; }</code> | Id of the open app, or null for the home screen. |
| <code>string Arg { get; }</code> | What it was opened with: a conversation, a post. Up to the app. |
| <code>int Revision { get; }</code> | Goes up when an app is opened or closed. |
| <code>bool IsOut { get; }</code> | It's in the player's hand, raised or not. |
| <code>bool IsUp { get; }</code> | The player is looking at it and has the cursor. |
| <code>PhoneNote Note { get; }</code> | The last one that came in, until it's pressed. It pops up and leaves again: only the app's badge stays. |
| <code>RealTimeSince SinceNote { get; }</code> | A notification just came in. Time since, for the banner. Normally <code>1000</code>. |

**Methods**

| | |
|---|---|
| <code>PhoneAppAttribute App(string id)</code> |  |
| <code>void Open(string app, string arg = null, bool stacked = false)</code> | Open an app. With stacked, going back returns to the one that's open now. |
| <code>void Home()</code> |  |
| <code>void Leave()</code> | Leave the open app, for the one that opened it if there is one. |
| <code>void Notify(string app, string title, string text, string arg = null)</code> | On this client: show a notification, on the phone or at the edge of the screen while it's put away. Pressing it opens the app with arg. Nothing happens while that very thing is on screen. |
| <code>void Dismiss()</code> |  |
| <code>int BadgeOf(string app)</code> |  |
| <code>void SetBadge(string app, int count)</code> |  |
| <code>SoundHandle Play(string sound, float volume = 1, Vector3? at = null)</code> | One of phone/sounds: ring, ping, pop, tap, dialling, ended, shutter. Only for this player, unless it's given a place. |


## PhoneNote

*record*

**Values**

| | |
|---|---|
| <code>string App { get; }</code> |  |
| <code>string Title { get; }</code> |  |
| <code>string Text { get; }</code> |  |
| <code>string Arg { get; }</code> |  |

**Methods**

| | |
|---|---|
| <code>PhoneNote(string App, string Title, string Text, string Arg)</code> |  |


## PhoneParty

*class (static)*

Parties: a few people who stay together. The host keeps them in memory, by SteamId, so somebody who drops out and comes back soon is still in. Only members are told who's in one.

**Values**

| | |
|---|---|
| <code>const int MaxName</code> | <code>24</code> |
| <code>const float InviteTime</code> | Seconds to accept an invitation. <code>120</code> |
| <code>string[] Colors</code> |  |
| <code>PartyInfo Mine { get; }</code> | On this client: the one we're in, or null. |
| <code>IEnumerable&lt;PartyOffer&gt; Invites { get; }</code> |  |
| <code>IReadOnlyList&lt;PartyOffer&gt; Found { get; }</code> | Parties that take requests, from the last time we asked. Normally <code>[]</code>. |
| <code>int Revision { get; }</code> | Goes up when anything here changes. |
| <code>bool IsLeader { get; }</code> |  |
| <code>bool MayInvite { get; }</code> |  |
| <code>IEnumerable&lt;RpPlayer&gt; Others { get; }</code> | On this client: the others in it who are here. |

**Methods**

| | |
|---|---|
| <code>bool Same(RpPlayer a, RpPlayer b)</code> | They're in a party together. Clients only know this of their own party. |
| <code>bool IsWithMe(ulong steamId)</code> | On this client: they're in our party. |
| <code>void Create(string name, string color)</code> |  |
| <code>void Invite(ulong steamId)</code> | Makes a party first when you aren't in one. |
| <code>void Leave()</code> |  |
| <code>void Ask(string id)</code> |  |
| <code>void Find()</code> | Fills Found. |
| <code>void Answer(PartyOffer invite, bool yes)</code> |  |
| <code>void Rename(string name)</code> |  |
| <code>void Recolor(string color)</code> |  |
| <code>void Kick(ulong who)</code> |  |
| <code>void MakeLeader(ulong who)</code> |  |
| <code>void LetIn(ulong who, bool yes)</code> |  |
| <code>void ToggleInvites()</code> |  |
| <code>void ToggleFriendlyFire()</code> |  |
| <code>void ToggleOpen()</code> |  |
| <code>void Disband()</code> |  |


## PhoneCalls

*class (static)*

Phone calls. The host rings people and says who's in which call (on PhoneUser); RpVoice carries the voices. A call goes on while the phone is put away.

**Values**

| | |
|---|---|
| <code>const float RingTime</code> | Seconds until nobody is going to answer. <code>25</code> |
| <code>bool IsIn { get; }</code> | We're in a call, or ringing somebody. |
| <code>bool IsRinging { get; }</code> | Somebody is ringing us. |
| <code>bool IsTalking { get; }</code> | Somebody else picked up as well. |
| <code>RealTimeSince SinceTalking { get; }</code> | Since the first of them picked up. |
| <code>string EndedBecause { get; }</code> | Why the last call ended, and when. Normally <code>""</code>. |
| <code>RealTimeSince SinceEnded { get; }</code> | Normally <code>1000</code>. |
| <code>bool IsAsking { get; }</code> | We asked the host to ring somebody and it hasn't said anything yet. |
| <code>ulong Asked { get; }</code> | Who we last rang from here. 0 for the party, or for AskedLine. |
| <code>string AskedLine { get; }</code> | The number we last rang, when we don't know whose it is. Otherwise empty. Normally <code>""</code>. |
| <code>string Line { get; }</code> | The number we're ringing that isn't a person's, or empty. |
| <code>IEnumerable&lt;PhoneUser&gt; Others { get; }</code> | Who else is in our call, or being rung for it. Those who picked up first. |
| <code>string Title { get; }</code> | Who it is we're talking to: a name, or a few. |

**Methods**

| | |
|---|---|
| <code>bool InSameCall(RpPlayer a, RpPlayer b)</code> | Both of them picked up. |
| <code>bool HearsOnPhone(RpPlayer speaker, RpPlayer listener)</code> | The listener has this voice in their ear, however far away it is. |
| <code>void Call(ulong steamId)</code> | On this client: ring somebody. |
| <code>void CallNumber(string number)</code> | On this client: ring a number that isn't a person's. The host knows what it belongs to. |
| <code>void CallParty()</code> | On this client: ring everyone in the party. |
| <code>void Add(ulong steamId)</code> | On this client: ring one more person for the call we're in. |
| <code>void Answer()</code> |  |
| <code>void HangUp()</code> | Hang up, or decline when it's ringing. |
| <code>void ShowCall()</code> | Bring up the call's screen, taking the phone out if need be. |
| <code>void ClearRecents()</code> |  |


## PhoneMessages

*class (static)*

Text messages between phones. The host delivers them and keeps the last ones of each pair of people, so those for somebody who's away are there when they come back. What the party writes isn't kept.

**Values**

| | |
|---|---|
| <code>const int MaxText</code> | <code>250</code> |
| <code>const int MaxKept</code> | <code>60</code> |
| <code>int Revision { get; }</code> | Goes up when anything here changes. |
| <code>IEnumerable&lt;PhoneChat&gt; Chats { get; }</code> | With people, newest first. The party's isn't in it. |
| <code>(ulong To, float Sent)? Sending { get; }</code> | On this client: the video that's on its way, who to, and how much of it has gone, 0 to 1. |

**Methods**

| | |
|---|---|
| <code>PhoneChat With(ulong steamId)</code> | The conversation with someone, or with the party for 0. |
| <code>string NameOf(PhoneChat chat)</code> |  |
| <code>string Draft(string arg)</code> |  |
| <code>void SetDraft(string arg, string text)</code> |  |
| <code>void Open(ulong steamId)</code> | On this client: open the conversation with somebody. |
| <code>void OpenParty()</code> |  |
| <code>void Load(PhoneChat chat)</code> | On this client: ask the host for the whole conversation, if we only have the last line. |
| <code>void MarkRead(PhoneChat chat)</code> | On this client: it's on screen, so it's read. |
| <code>void Send(ulong to, string text, string picture = "", string clip = "")</code> | On this client. 0 sends it to the party. |
| <code>void SendPhoto(ulong to, Photo photo)</code> | On this client: share one of your own photos or videos with someone, or with the party for 0. |
| <code>bool IsBlocked(ulong steamId)</code> |  |
| <code>void Block(ulong steamId, bool on)</code> | On this client: stop someone's messages and calls, or let them through again. |
