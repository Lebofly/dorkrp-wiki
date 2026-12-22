---
icon: material/pickaxe
description: Break ore from veins, then sell it or refine it for more.
---

# Mining

Swing a pickaxe at veins of ore, carry the pieces to the ore exchange and get paid. It's legal. All numbers here are the ones the game has by default.

## How to start

Buy a pickaxe in the shop for $60 (anyone can mine), or take the Miner job.

| Miner job | |
| --- | --- |
| Category | Citizens |
| Salary | :material-cash: $35 |
| Places | 6 |
| Starts with | Pickaxe |
| Extras | A larger aim spot on the glowing crack |

## Play step by step

You can change the keys in the settings. These are the default ones.

1. Take out your pickaxe. Hold ++right-button++ to be shown the way to ore or to the exchange. The phone's map also has a Mining pin.
2. Hold ++left-button++ on a vein and keep your aim on the glow. A precise hit counts three times as much as a normal one.
3. Each vein gives 3 pieces. An empty vein grows back after 24 seconds, usually with a different mineral.
4. Land two precise hits on a piece to make it **high grade**, worth 50% more.
5. When your bag is full, go to an ore exchange and press ++e++.
6. Choose **Sell bag** to be paid at once, or **Refine bag** to wait and earn more.

Your bag holds 8 pieces at first. Upgrades take it up to 32.

## Refining

You need the Refinery upgrade. The refinery takes one batch at a time, and you can collect it at any exchange.

| Refinery level | Worth | Time |
| --- | --- | --- |
| 1 | 50% more | 48 s |
| 2 | 70% more | 36 s |
| 3 | 90% more | 24 s |

## Minerals

The chance is how often a random vein holds that mineral. You can see it in the TAB menu too.

| Mineral | Price | High grade | Chance |
| --- | --- | --- | --- |
| Copper | $6 | $9 | 23% |
| Iron | $8 | $12 | 20% |
| Amber | $11 | $16 | 13% |
| Silver | $15 | $22 | 9% |
| Cobalt | $12 | $18 | 8.6% |
| Sulfur | $14 | $21 | 7.5% |
| Gold | $23 | $34 | 5.5% |
| Obsidian | $28 | $42 | 4.4% |
| Amethyst | $38 | $57 | 3% |
| Ruby | $45 | $67 | 2.6% |
| Emerald | $58 | $87 | 1.9% |
| Diamond | $85 | $127 | 1.5% |

## Orders

Orders are little goals that add a bonus to your haul. The bonus is paid when you sell or refine. Only ore you mined by hand counts. They come round in turn.

| Order | Bonus |
| --- | --- |
| Mine 6 pieces | $18 |
| Find 3 different minerals | $24 |
| Cut 3 high-grade pieces | $30 |

Finish 50 orders and find all 12 minerals to become a master miner, which doubles the bonuses.

## Upgrades

Buy these from the Mining page of the TAB menu (++tab++). They're permanent.

| Upgrade | Level 1 | Level 2 | Level 3 | What it does |
| --- | --- | --- | --- | --- |
| Pickaxe | $120 | $360 | $960 | Fewer hits for each piece |
| Ore bag | $85 | $255 | $680 | 4 more pieces of room per level |
| Refinery | $200 | $600 | $1600 | Lets you refine, see above |
| Auto drill | $450 | $1350 | $3600 | Mines 1 copper every 90, 60 or 45 s. Holds 6, 12 or 18 |

The auto drill works while you're offline and stops when it's full. Empty it into your bag at an exchange.

Mastery upgrades need the matching upgrade at level 3, and 8, 20 and 35 finished orders for their three levels.

| Mastery upgrade | Needs | Cost per level | What it does |
| --- | --- | --- | --- |
| Precision cutting | Pickaxe 3 | $1400, $2800, $5600 | High grade is worth 65, 80 or 100% more |
| Freight crates | Ore bag 3 | $1000, $2000, $4000 | 4 more pieces of room per level |
| Alloy blending | Refinery 3 | $1800, $3600, $7200 | Refining 3 or more minerals together adds 10, 20 or 30% |
| Drill crew | Auto drill 3 | $2400, $4800, $9600 | Drill takes 36, 30 or 25 s. Holds 24, 30 or 36 |

!!! tip "Where the money is"
    Aim for the glow: it's faster and makes high grade ore. Early on, an Ore bag saves you walking. A Refinery pays more if you can wait.

The TAB menu also shows your business, mastery, minerals and ore bag, and there's a **Most mined** leaderboard. Its champion is called Rock Star.

## For server owners

Superadmins place things with the toolgun's **Setup** list (**Mineral spawn** and **Ore refinery**) or with commands. A vein can hold one fixed mineral or a random one. Put them on level ground. A map can have up to 80.

| Command | What it does |
| --- | --- |
| `/minevein` | Adds a vein |
| `/minedepot` | Adds an ore exchange |
| `/mineremove` | Takes one away |

Rp Downtown comes with one exchange and six veins. On other maps you need at least one of each. Yield, regrowth, bag size and prices are on the Addons page. See [addon settings](../reference/addon-settings.md).
