---
icon: material/medical-bag
description: What happens when you're badly wounded, how to help somebody and how medics get paid.
---

# Being downed

A wound that would kill you usually puts you on the ground instead. You bleed until somebody helps. All numbers here are the defaults, which a server owner can change.

## When you're down

You can look around and talk, but you can't move yourself, use things or use commands that need you on your feet. A timer shows how long you have.

| Key | What it does |
| --- | --- |
| ++e++ | Call a medic (you can call again after 15 seconds) |
| Hold ++g++ | Give up and die (or type `/suicide`) |

Keys can be changed in the game's settings. You can't give up in handcuffs, or while you're wanted by the police.

| What | Value |
| --- | --- |
| Health on the ground | 40 |
| Time to bleed out, a medic is around | 90 seconds |
| Time to bleed out, no medic around | 45 seconds |

A medic counts as around if they're alive, on their feet, not arrested and not away from their computer. Damage takes from your health on the ground, so being hit again shortens your time or kills you.

## What still kills you at once

- A hit that goes 60 or more past the health you had left, such as a big explosion up close or a very long fall.
- A shot to the head doing 60 damage or more, such as from a scoped rifle.
- Enough further damage while you're down.

## Helping somebody

Stand close and look at them.

| Key | What it does |
| --- | --- |
| Hold ++e++ | Press on the wound, or with a medkit out, get them up |
| ++r++ | Drag them, and press again to let go |

| Action | Medic | Anybody else |
| --- | --- | --- |
| Stop the bleeding | 6 seconds | 12 seconds |
| Get them up with a medkit | 6 seconds | Not allowed |

Stopping the bleeding doesn't get them up. While you press, their blood runs out much more slowly. Progress is kept if you let go.

Once the bleeding has stopped, a medic can get them up, with 35 health. If nobody does, they get up by themselves after 2 minutes, with 15 health. Dragging moves you slowly and puts your weapon away.

## For medics

The **Medic** job comes with a medkit. A medic call shows where the patient is. Look at their sign and press ++e++ to tell them you're coming.

The city pays you **$150** for getting somebody on their feet. It doesn't pay:

- for somebody you or your party put down, or a member of your own party who had an accident
- for the same patient again within 10 minutes, whoever the medic is

## Dying and leaving

- Bleeding out or giving up counts as a kill for whoever put you down.
- Leaving the server while down is the same as dying. In handcuffs, you go to a cell instead if the map has one.
- What death costs you is the same as any other death. See [Life in the city](../play/world.md).
- If the addon is switched off, everybody stands up.

## Police

The police can't arrest you while you're bleeding or getting up. Stop the bleeding first. A downed suspect who is arrested comes round with 15 health. See [Police](../play/police.md).

## Tips

- Call a medic right away. The timer is already running.
- If you're not a medic, press on the wound, then find one.
- Drag somebody behind cover before you press.
- Keep your medkit out when you arrive: holding ++e++ or ++left-button++ treats.

## For server owners

Nothing needs placing on any map. Times, health, pay, dragging speed and which kinds of damage put people down are in [Addon settings](../reference/addon-settings.md). If **Only medics get people up** is off, anybody with a medkit can, taking twice as long as a medic.
