---
icon: material/fish
description: Cast a line, land the fish and sell your bag at the fish market.
---

# Fishing

Buy a rod, fish any water in the city and sell what you catch. It's legal, so the police have no quarrel with it. All numbers here are the ones the game has by default.

![A player fishing from the water's edge](../images/fishing.jpg){ loading=lazy }

## How to start

Anyone can fish with a rod from the shop (`/buy`, under Fishing). The Fisher job gets a rod for free and better results.

| Fisher job | |
| --- | --- |
| Category | Citizens |
| Salary | :material-cash: $35 |
| Places | 4 |
| Starts with | Fishing rod |
| Extras | Better luck with rare and big fish, and 20% more at the market |

| Item | Price | What it does |
| --- | --- | --- |
| Fishing rod | $120 | Everything you need to start |
| Carbon rod | $750 | Casts further, is gentler with big fish and finds better ones |
| Tin of worms | $30 | Press ++e++ on it for 10 worms. You can have 3 tins |

Bait makes fish bite sooner and helps your luck with better ones. A worm is used up when a fish bites.

## Play step by step

You can change the keys in the settings. These are the default ones.

1. Take out your rod and face the water.
2. Hold ++left-button++ to charge the cast, then let go. A full charge takes about a second. The float has to land on water.
3. Wait. It takes about 14 seconds on average, and less with bait.
4. If the float only twitches, that's a nibble. Don't click yet, or you start waiting again.
5. When the float goes under, press ++left-button++ to strike. You have a bit over a second. A very fast strike gives you a head start.
6. Hold ++left-button++ to reel in, and watch the tension bar.
7. Land the fish. It goes in your bag.
8. Go to a fish market stall and press ++e++. That sells your whole bag.

Press ++right-button++ to stop fishing. Changing weapon, walking too far, dying or being cuffed also ends it.

### Reeling in

- Keep the bar in **Just right**. Staying there builds a rhythm and you reel faster.
- Too much tension snaps the line. Ease off when the bar gets near the top.
- Too little for more than a moment and the fish gets off.
- The game warns you before the fish runs. Let go of the button.
- A clean catch, never close to snapping and never left slack, is worth 10% more. Junk doesn't count.

## Your bag and the TAB menu

Your bag holds 12 fish. You can't cast with a full one. You keep it when you die or get arrested.

Press ++tab++ and open **Fishing** for the fish log, your bag and the records. The phone's map has a Fishing pin. The stall shows a records board, legendary catches are announced to the whole server, and the spawn hall has a leaderboard for the heaviest fish. `/showfish` shows your best fish to the people around you.

## The fish

The price is for a middling fish. A small one sells for as little as 0.7 times that, a big one up to 1.5 times.

| Fish | Rarity | Weight (kg) | Price |
| --- | --- | --- | --- |
| Tin can | Junk | 0.02 to 0.05 | $1 |
| Old boot | Junk | 0.5 to 1.2 | $2 |
| Minnow | Common | 0.01 to 0.06 | $9 |
| Herring | Common | 0.1 to 0.7 | $13 |
| Perch | Common | 0.2 to 1.6 | $17 |
| European herring | Uncommon | 0.2 to 0.9 | $24 |
| Trout | Uncommon | 0.5 to 4.5 | $32 |
| Pike | Uncommon | 1 to 11 | $40 |
| Chain pickerel | Rare | 0.6 to 4 | $58 |
| Carp | Rare | 3 to 20 | $66 |
| Salmon | Rare | 2 to 14 | $74 |
| Rainbow perch | Very rare | 0.4 to 2.2 | $150 |
| Coho salmon | Very rare | 3 to 13 | $190 |
| Golden minnow | Legendary | 0.02 to 0.09 | $420 |
| Golden trout | Legendary | 1 to 6 | $600 |
| Bull shark | Legendary | 40 to 110 | $900 |

!!! tip "Getting more for your time"
    Bait, the carbon rod and the Fisher job all help with rare and big fish. Reel cleanly for the extra 10%.

## For server owners

Superadmins can place things with the toolgun's **Setup** list (**Fish market**) or with commands. You can have more than one market.

| Command | What it does |
| --- | --- |
| `/fishmarket` | Puts a fish market where you're looking |
| `/fishwater [length] [width]` | Marks water, when the map's water isn't recognised. Look at the middle of it. 800 inches by default |
| `/fishremove` | Takes away the market or marked water |

Rp Downtown comes ready. On other maps, place a market, and mark the water if casting on it says it isn't water. Prices, bag size, bite time and who may fish are on the Addons page. See [addon settings](../reference/addon-settings.md).
