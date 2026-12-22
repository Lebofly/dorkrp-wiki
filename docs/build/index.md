---
icon: material/hammer-wrench
description: How to spawn props, move them, protect them and stay within the building limits.
---

# Building

You can build your own shops, bases and clubs from props (loose objects such as walls, crates and chairs), then add doors, lights and wiring. This page covers the basics. Numbers here are the defaults, and the server owner can change them.

Distances are in units, the game's own measure. Keys shown are the defaults and you can change them.

## The build menu

Hold ++q++ to open the build menu and let go to close it. Use the pin button to keep it open.

| Tab | What's in it |
| --- | --- |
| Props | Everything you can spawn, sorted into categories |
| Entities, Weapons, Vehicles | Free spawning. Only admins can by default. Everybody else buys these with money |
| Undo | A list of what you've built |
| Tools | The [toolgun's tools](tools.md) |
| Prop protection | Buddies and sharing |

Admins may see extra tabs, such as Setup (see [Map setup](../server/map.md)) and Build rules.

## Spawning props

1. Hold ++q++ and pick a category, or type in the search box. Search looks in every category.
2. Click a prop. It appears in front of you, resting on whatever is there.
3. Right click a tile to add it to your favourites (up to 100) or copy its name.

The toolbar shows how many props you have out of your limit. A greyed out tile says why you can't spawn it. You can also type `/prop <model>` in chat.

Props spawn **frozen**, so they stay where they are until you unfreeze them.

By default a prop can be at most 200 units along its longest side, 1,000 kg, and 400,000 cubic units. Spawning is free unless the server sets a price per prop.

You can't build while you're dead, downed, arrested, jailed, handcuffed or asleep, or inside a no-building area.

## Moving things with the physgun

Everybody carries the physgun. It can move your own things, and other people's if they let you.

| Control | What it does |
| --- | --- |
| Hold ++left-button++ | Pick up and carry |
| Mouse wheel | Bring it nearer or push it away |
| Hold ++e++ and move the mouse | Turn it |
| ++shift++ while turning | Snap to 45 degrees |
| ++alt++ while turning | Snap to 15 degrees |
| ++right-button++ while carrying | Freeze it in place |
| ++r++ | Unfreeze the prop and everything joined to it |

It works up to 3,000 units away, but not through walls. Letting go drops the thing where it is. You can't throw with it, and two people can't pull the same thing.

## Lifting with your hands

With empty hands selected you can lift loose, unfrozen things up close. Hold ++left-button++ to lift, use the wheel to move it nearer or further, and hold ++right-button++ to turn it. Hands lift up to 100 kg, more with the Strong arms [skill](../play/skills.md). They can't lift vehicles or wiring parts, or anything you're standing on.

## See-through props

A prop turns see-through and lets people walk through it while somebody is carrying it, or while somebody is standing inside it. It goes solid once everyone is clear. This stops props being used to trap or crush people.

## Undo and clean up

- Press ++z++, or type `/undo`, to take back the last thing you built.
- The Undo tab lists your newest builds, so you can remove any one of them.
- **Remove all I've built** in the same tab (click twice), or `/cleanupmine`, clears everything.

When you leave the server, what you built stays for 60 seconds and is then removed. The Safe keeping [skill](../play/skills.md) makes that longer.

## Snapping to a grid

Tools that place or join things show a grid on the face you aim at. Hold ++alt++ to keep that face and snap to the grid's corners, which are 4 units apart. The Precision tool in [Tools](tools.md) moves and turns a prop by exact amounts.

## Buddies and prop protection

Nobody else can move, edit or remove what you build unless you let them. Staff can.

You can let people in for four things, each on its own:

| Permission | Lets them |
| --- | --- |
| Physgun | Move your things |
| Tools | Use the toolgun and wiring on them |
| Use | Use them where the server protects use |
| Damage | Damage them where the server protects against damage |

- **Buddies** can do this with all your things. Add them in the Prop protection tab, or with `/buddy <player>`. Add words to limit it, such as `/buddy Sam physgun tools`. You can have 32. Remove one with `/unbuddy <player>`.
- **Sharing** covers one build. Aim at it and type `/shareprop <player or all>`, or use the Share tool. `/unshareprop` stops it.

Buddying only goes one way: your buddy doesn't get to let you touch theirs.

!!! note "Use and damage"
    By default anybody can use things such as lights, and damage rules don't protect them. A server can turn protection on for either. Keypads, tills and buttons are always meant for other people.

## Limits

Each kind of thing has a limit per player. By default admins and above skip the limits.

| Kind | Players | Moderators |
| --- | --- | --- |
| Props | 40 | 60 |
| Joints (welds, ropes and so on) | 40 | 60 |
| Lights from the Light tool | 4 | 6 |
| Keypads | 4 | 6 |
| Fading doors | 4 | 6 |
| Wheels, thrusters and hoverballs | 4 | 6 |
| Wiring parts | 60 | 80 |
| Wires | 120 | 160 |
| Custom screens | 8 | 10 |

A server can also turn single tools off, or keep them for certain jobs or ranks.

## Copying builds

- **[Stacker](tools.md)** repeats a prop in a row.
- **[Duplicator](tools.md)** copies a whole contraption. Only admins have it by default.
- **[Saved stations](stations.md)** keep a wired build in a file and put it back with one click.

## Next

- [Tools](tools.md) for welding, painting, doors and more.
- [Wiring](wiring.md) to make things react to each other.
- [Shops](shops.md) to sell from your build.
