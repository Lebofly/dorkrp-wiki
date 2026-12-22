---
icon: material/cctv
description: Cameras, speakers, radio, YouTube, phone links, intercom, lights and performance settings.
---

# Media

Cameras, music and light shows are built from wiring parts and your [phone](../play/phone.md). If wiring is new to you, read [Wiring](wiring.md) first. Numbers are the defaults.

## Cameras and screens

1. Put up a **Camera**. Set its name, tilt, turn, swing and how wide it sees.
2. Put up a **Screen**.
3. Wire the camera's **Picture** to the screen's **Picture**.

You can also watch your cameras anywhere in the **Cameras** app on your phone, and turn your own camera from there. A wire on the camera's **Turn** takes priority. A camera's picture only works on your own screens, or on those of people you've made buddies.

## Phone links

A **phone link** joins your build to your phone. Yours is paired already. Others press ++e++ on it to pair, up to 8 of them. With **Only buddies can pair** ticked (on unless you change it), only your buddies can.

What you wire decides what shows in the **Devices** app.

| Wire | On the phone |
| --- | --- |
| **Button**, **Switch** or **Number** out to something | A button, a switch, a number with plus and minus |
| A value into **Reading** | The value |
| A camera into **Camera** | A live view |
| **Audio** out to a speaker | Music and talking controls |
| **Picture** out to a screen | Your phone camera and videos |

Its other ports:

- **Notify** sends a notification to paired phones. Set the words in the tool, or wire **Message**. At most one every 2 seconds.
- **Near** is on while a paired player with a phone is close (150 units, or the **A phone is near within** setting). Wire it to a fading door and it opens as you walk up. **Who** names them.
- **Ringing** is on while your phone rings.
- **Paid** pulses when somebody sends you money from their phone, and **Amount** says how much.

## Music on speakers

1. Place a **Phone link** and one or more **Speakers**.
2. Wire the link's **Audio** to each speaker's **Music**.
3. Play something from the **Music** app, picking your link, or from the **YouTube** app.

Speakers come in three sizes. Sound gets quieter with distance and behind walls.

| Size | Carries about |
| --- | --- |
| Small | 1,000 units |
| Club speaker | 2,000 units |
| Stack | 3,500 units |

A speaker's **Volume** input goes from 0 to 100. Wire the link's **Playing** to a screen to show what's on. A speaker only takes your own link, or one whose owner has made you a buddy.

### Radio stations

The Music app has a list of stations. You can search for more with [Radio Browser](https://www.radio-browser.info), or add a stream's address. Your added stations are saved on your computer. A server can stop added stations being played on speakers.

The Music app can also play just for you, on your phone.

### YouTube

Play a video from the YouTube app to a link. YouTube can't be placed in the world as neatly as radio: it gets louder near a speaker but comes from no direction, and **Sound levels** can't hear it.

!!! note "When a video stops halfway"
    Videos on YouTube used to stop after about 40 seconds and go black, because of [a problem in s&box's own browser](https://github.com/Facepunch/sbox-public/issues/12833). It was marked as fixed on 17 December 2026. If you still see it, look for an update of s&box. Radio never had it.

## Talking through speakers

In the Devices app, turn on **Talk through the speakers**, then hold ++v++ and speak. Your phone has to stay out. A server can turn this off.

## Videos and live pictures on screens

Wire the link's **Picture** to a screen's **Picture**. Then in Devices:

- **Show my camera** puts your phone camera on the screen, live.
- **Choose** puts a Glimpse video on it, repeating until you stop it. Glimpse is the phone's picture app.

## Lights and signals

Lights do nothing by themselves until you wire movement or colour into them. These are the parts to start with:

| To get | Use |
| --- | --- |
| A moving beam | **Wave** into a spotlight's **Turn** or **Tilt** |
| A rainbow | **Wave** from 0 to 360 into a **Colour mixer** Hue, then its **Colour** into a light |
| Flashing on the beat | **Beat clock** **Beat**, through **Fade**, into **Brightness** |
| Lights that follow music | **Sound levels** **Bass** or **Loudness** into a light |
| A sequence of colours | **List**, with a button or beat on **Next** |
| Chasing patterns | A counter or **Beat clock** **Count** into **Step** |

Several waves that each start a little later make lights follow one another. A **Smoke machine** makes beams easier to see. All ports are in [Wiring parts](parts.md).

!!! warning "Flashing lights"
    Your phone has a setting that stops flashing lights. With it on, lights change slowly for you.

## Performance settings

These are on your own computer. Type them into the console.

| Setting | Controls | Default | Range |
| --- | --- | --- | --- |
| `dorkrp_cameras` | Camera pictures drawn each second, shared by all screens in view. 0 turns them off | 12 | 0 to 30 |
| `dorkrp_screens` | Custom screens drawn at once. 0 turns them off | 12 | 0 to 40 |

Only nearby cameras, screens, music and videos are drawn or played, so you can't hear every speaker in the city at once. To turn speakers down or off, use **Speakers near you** in the Devices app.
