---
icon: material/chat
description: Chat channels and their range, voice, roleplay commands, parties, letters, billboards, names and reports.
---

# Chat

Talk by typing or by voice. Most talk only reaches people near you, the way it would in a real street.

Ranges here are the defaults, in game units. A person walks about 160 units a second. While you type or talk, the game shows who can hear you.

Press ++enter++ to type. A message with no `/` in front is normal talk. Messages can be up to 300 characters.

## Channels

| Type | Who gets it | Use it for |
| --- | --- | --- |
| Plain text or `/say <text>` | 250 units | Talking |
| `/w <text>` or `/whisper` | 90 units | Quiet words |
| `/y <text>` or `/yell` | 550 units | Shouting |
| `/me <action>` | Nearby | Describing what your character does |
| `// text` or `/ooc` | Whole server | Talk out of character, as yourself |
| `/looc <text>` | Talk range | Quiet out-of-character talk |
| `/pm <player> <text>` | One person | Private message |
| `/r <text>` | Last private message | Replying |
| `/g <text>` or `/group` | Your group or job | Team talk |
| `/p <text>` or `/party` | Your party | Friends |
| `/advert <text>` or `/ad` | Whole city | Selling and announcements |
| `/radio <text>` | Same radio channel | Radio talk |
| `/911 <text>` or `/cr` | Police | Calling for help |
| `/broadcast <text>` | Whole city | Mayor only, or the captain if there's no mayor |

Put a name with spaces in quotes, such as `/pm "Sam Jones" hello`. Server staff can read private messages in the log. Adverts wait 15 seconds between posts. Set your radio channel with `/channel <0-100>`. Radio messages don't show names.

The dead and sleeping can't talk in character, though out-of-character chat still works when you're dead. Staff can mute players, and servers can switch `//` off.

`/roll` rolls a number up to 100, or up to the number you give. `/motd` shows the message of the day.

## Voice

Hold ++v++ to talk. People within 550 units hear you, quieter the further off they are. You can't use it while dead or asleep. Phone calls reach any distance. See [phone](phone.md) and [screens and media](../build/media.md).

## Parties

A party is a group of up to 8 friends that works from the phone. Invite with `/partyinvite`, leave with `/partyleave` and talk with `/p`. The [phone page](phone.md) has the rest.

## Gestures

`/act` lists the gestures. Some have their own command: `/sit`, `/wave`, `/dance` and `/handsup` (or `/surrender`). Others include `bow`, `laugh`, `point`, `nod`, `shake`, `kneel` and `lounge`, used as `/act <name>`. You can also pick them from the side of the main menu. Moving stops a gesture.

## Letters

`/write <text>` makes a handwritten letter, and `/type <text>` a typed one. Use `//` for a new line. Letters hold up to 1,000 characters. Press ++e++ to read one. Anyone can sign it once, and the owner can tear it up. You can have 10 lying around.

## Billboards

`/placebillboard <heading> // <text>` stands an advert board on flat ground in front of you. The heading takes 40 characters and the text 240. You can have 3. Use it again to take it down. Others can break it. The mayor has separate law boards, see [mayor](mayor.md).

## Names

`/rpname <new name>` changes your character's name. It has to be:

- 3 to 30 characters, with at least 2 letters
- Letters, numbers, spaces, hyphens, dots and apostrophes, from one alphabet
- Not taken by someone else

You can change it once a minute, not while arrested, cuffed or wanted. The server announces it. Servers can turn name changes off.

## Chat sounds

A short message that exactly matches a set phrase also plays a sound to the people who hear you. The built-in phrases are:

| Kind | Say one of |
| --- | --- |
| Greetings and goodbyes | hello, hi, hey, good morning, good evening, bye, goodbye, see you, later |
| Answers | yes, yeah, yep, ok, okay, sure, no, nope, never, no way |
| Manners | thanks, thank you, cheers, nice, great, awesome, perfect, sorry, my bad, oops |
| Calls | stop, halt, freeze, wait, help, help me, police, come here, follow me, over here |
| Others | what, huh, why, who, deal, its a deal, knock knock, open up, boom, caw, ribbit |

There's a few seconds between sounds. Server owners can change the list or turn sounds off.

## Clicking a name

Click a name in chat to find the player in the list, mute their voice, hide their chat, report them, copy the message or open their Steam page.

## Reporting to staff

Start a message with `@`, or use `/report <text>`. Only staff see it. Say who did what and where. Later messages add to your open report, and it's saved if no staff are on. `/staff` shows who is on.
