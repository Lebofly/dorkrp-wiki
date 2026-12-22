---
icon: material/chip
description: Every wiring part with its inputs, outputs and settings.
---

# Wiring parts

Every part and everything else you can wire, with its ports. A port's name here is exactly what you see in the game. New to wiring? Start with [Wiring](wiring.md).

Inputs take values and outputs give them. Where a part has both a setting and an input for the same thing, the wire wins. Numbers are the defaults. Parts count towards your wiring limit unless noted.

## Inputs

| Part | Inputs | Outputs | Settings (default) |
| --- | --- | --- | --- |
| Button | **Lock**: can't be pressed while on | **Pressed**: a pulse, or on and off in turn. **By**: who pressed it | Says, Colour, Stays down until pressed again, Only you and your buddies |
| Sensor | - | **Sees**: on while anything is in range. **Count**. **Name**: the nearest | Looks for: People or Things. Range 30 to 500 (120). Ignore me and my things |
| Laser | **Off** | **Cut**: on while something is in the beam. **Distance**. **Name**: what cut it last | Looks for: People, Things or Both. Range 30 to 800 (250). Colour. People can see the beam |
| Dial | **Set**: go to this number. **Lock** | **Value**. **By** | What it sets, Lowest (0), Highest (100), Goes up by (10), Only you and your buddies |
| Microphone | **Off** | **Heard**: a pulse. **Said**: what was typed. **By** | Listens for ("open sesame", empty for anything). Range 40 to 300 (120). Only you and your buddies |
| ID reader | **Lock** | **Allowed**: a pulse. **Denied**: a pulse. **Name**. **Job** | Lets in: you and your buddies, anyone, a job group or one job |
| Camera | **Turn**: -60 to 60. **Off** | **Picture** | Name on your phone, Tilt (-20), Turn, Swing to and fro, How wide it sees (70) |

- A **sensor** looking for Things notices items such as food and dropped weapons, not props or other parts.
- A **dial** is turned with ++e++: look at its right side for up, its left for down.
- A **microphone** hears what people type in chat near it. Whispers are too quiet.
- An **ID reader** is used with ++e++.

## Logic

| Part | Inputs | Outputs | Settings (default) |
| --- | --- | --- | --- |
| Value | - | **Value** | Number or text (1) |
| Logic | **A** to **D**, or fewer (below) | **Out** | Does. B, when nothing is wired to it |
| Formula | **A**, **B**, **C**, **D** | **Out** | Formula |
| List | **Next**, **Back**, **Random**, **Place**, **Reset** | **Out**, **After**, **Place** | Values with commas between, up to 32 |
| Wave | **Run**, **Seconds**, **Restart**, **Lowest**, **Highest** | **Out**, **Round**: a pulse each round | Shape, Lowest (0), Highest (100), Seconds a round (2), Starts this far into it |
| Beat clock | **Run**, **Tap**, **Tempo**, **Now** | **Beat**, **Bar**, **Count**, **Seconds**, **Tempo** | Beats a minute, 30 to 240 (120) |
| Colour mixer | Depends on its kind (below) | **Colour** | Makes it from |
| Fade | **Value**, **Seconds** | **Out** | Seconds to come down (0.4), From (100), Down to (0), Takes as long going up |
| Sound levels | **Audio** | **Loudness**, **Bass**, **Middle**, **Treble**, **Hit**, **Tempo**, **Heard** | - |

### Logic choices

| Does | Ports | Out is |
| --- | --- | --- |
| And, Or | A to D | On when all, or any, are on. Unwired ports are ignored |
| Not | A | On when A is off |
| Either | A, B | On when one is on, but not both |
| Equal, More than, Less than | A, B | On when the comparison holds |
| Contains | A, B | On when text A has B in it |
| Pick | If, A, B | A while If is on, otherwise B |
| Let through | If, A | A while If is on, otherwise nothing |
| Add, Multiply, Smallest, Largest, Join text | A to D | The result of the wired ones |
| Take away, Divide | A, B | The result |
| Round | A | A as a whole number |

### Memory

Memory remembers. Its ports depend on what it does.

| Does | Inputs | Outputs |
| --- | --- | --- |
| Switch | **Flip**, **Reset** | **Out**: turns over with each pulse |
| Latch | **Set**, **Reset** | **Out**: on from Set until Reset |
| Counter | **Up**, **Down**, **Reset** | **Count**, **Full**: on at the limit |
| Remember | **Value**, **Store**, **Reset** | **Out**: the value kept by Store |
| Dice | **Roll**, **Highest**, **Reset** | **Out**: 1 to the highest. **Rolled**: a pulse |

The setting "Counter stops at, or the dice's highest" goes from 0 to 1,000. 0 means no stop for a counter, and six sides for dice.

### Timer

| Does | Inputs | Outputs |
| --- | --- | --- |
| Repeat | **Run** (runs without a wire too) | **Out**: a pulse every so often |
| Wait | **Start**, **Cancel** | **Out**: a pulse when time is up. **Left** |
| Hold | **Start**, **Cancel** | **Out**: on until time is up. **Left** |

Seconds go from 0.2 to 300 (5).

### Wave, colour and beat

- **Wave shapes**: Smooth, Up and down, Up then back at once, On and off, Somewhere else each round.
- **Colour mixer**: Hue takes **Hue** (0 to 360), **Strength** and **Brightness** (0 to 100). Red, green and blue takes **Red**, **Green**, **Blue** (0 to 100). Two colours takes **A**, **B** and **Part** (0 is A, 100 is B).
- **Beat clock**: press a button wired to **Tap** in time with a song to set the tempo.
- **Sound levels** reads a [phone link](media.md) playing a radio station. It can't hear YouTube. Somebody has to be nearby to hear the music.

## Outputs

| Part | Inputs | Outputs | Settings (default) |
| --- | --- | --- | --- |
| Screen | **Text**, **Title**, **Picture**, **Off** | - | Heading, Before the value, After the value, Colour, Width 8 to 120 (30), Height 6 to 80 (16) |
| Custom screen | From its design | From its design | Design, Width (48), Height (30). Has its own limit |
| Speaker | **Play**: pulse for its sound. **Music**. **Volume** 0 to 100 | - | Size: Small, Club speaker or Stack. Sound. Volume |
| Door control | **Open**, **Lock** | **Open**, **Locked** | Stays open for 1 to 60 seconds (4) |

- A screen's size is set when you place it.
- Speaker sounds: Coins, Ding, High bell, Click, Buzzer, Clunk, Glass.
- A **door control** goes on the wall within reach of a building door you have the key to. It stops working if you lose the key. It stays open a while after **Open** goes off, so a pulse is enough.

## Lights

| Part | Inputs | Settings |
| --- | --- | --- |
| Lamp | **On**, **Blink**, **Colour** | Colour |
| Spotlight | **On**, **Colour**, **Brightness**, **Turn**, **Tilt**, **Width**, **Spread** | Colour, Brightness, Turn, Tilt -110 to 110, Width 0 to 60 (0 is a laser), Beams 1 to 7, Degrees between beams |
| Light strip | **On**, **Colour**, **Second colour**, **Brightness**, **Pattern**, **Step**, **Level** | Colours, Brightness, Pattern, Length 16 to 256, Up and down |
| Light panel | Same as light strip | Colours, Brightness, Pattern, Tiles wide and high 1 to 16, Size of a tile |
| Neon sign | **On**, **Colour**, **Brightness**, **Text** | Colour, Brightness, Says (up to 24 letters), Height, Width |
| Mirror ball | **On**, **Colour**, **Second colour**, **Brightness**, **Speed** | Colours, Brightness, Turns a minute -30 to 30 |
| Smoke machine | **Go**, **Colour**, **Amount** | Colour, Amount. Output **Ready**: on when it can go again |

- Lights are lit without a wire on **On**.
- Colour inputs take a name or a code, such as `red` or `#ff8800`.
- **Pattern** is 0 plain, 1 checks, 2 rings, 3 stripes, 4 scattered, 5 rainbow. **Step** moves the pattern along. **Level** is how much is lit, 0 to 100.

## Selling and links

| Part | Inputs | Outputs |
| --- | --- | --- |
| Till | **Open**, **Price**, **Name**, **Stock** | **Paid**, **Buyer**, **Sales**, **Taken** |
| Stock box | **Give**, **Lock** | **Stock**, **Item**, **Given**, **Taken**, **Seller** |
| Payout | **Pay**, **Amount** | **Paid**, **Failed**, **Total** |
| Radio | **Send** | **Got** |
| Phone link | **Notify**, **Message**, **Reading**, **Camera** | **Button**, **Switch**, **Number**, **By**, **Near**, **Who**, **Ringing**, **Paid**, **Amount**, **Audio**, **Playing**, **Picture** |

Tills, stock boxes and payouts are explained in [Shops](shops.md), phone links in [Media](media.md).

A **radio** sends what goes into **Send** out of **Got** on every other radio on the same channel, however far away. By default only your own radios hear each other. Tick **Other people's radios too** on both ends to share a channel.

## Other things with ports

These aren't wiring parts, so they use their own limits.

| Thing | Inputs | Outputs |
| --- | --- | --- |
| Fading door | **Open**: a pulse opens it for its set time, and it stays open while on | **Open** |
| Keypad | - | **Open**: on while the right code stands. **Denied**: a pulse for a wrong code |
| Light (Light tool) | **On**, **Brightness** 0 to 4 | - |
| Wheel, Thruster, Hoverball | **Drive** -1 to 1, **Steer** -1 to 1 | - |

A light without a wire stays as you left it.
