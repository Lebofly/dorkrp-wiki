---
icon: material/sprout
description: Grow a made-up crop, pack it and sell it without getting caught.
---

# Weed growing

This is a game system about a fictional crop. You plant it in pots, care for it, pack it and sell it in the game for in-game money. It's illegal in the city, so the police and thieves are after it. All numbers here are the ones the game has by default.

## How to start

Take the Grower job.

| Grower job | |
| --- | --- |
| Category | Underworld |
| Salary | :material-cash: $40 |
| Places | 4 |
| Starts with | Watering can |

The first time, you also get a starter kit: a lamp, a plant pot, a drying rack, a packing table, 3 fills of soil and 3 Quick Sprout seeds. It has no water barrel. The can starts full, so buy a barrel to refill it.

Only Growers can buy equipment and supplies, in the shop under Growing or on the **Equipment** tab of the Growing page (++tab++). That page also shows your plants, what's on you, the market and how it works.

## Equipment

| Item | Price | Most | What it does |
| --- | --- | --- | --- |
| Plant pot | $60 | 8 | Holds one plant |
| Sack of soil | $25 | | Fills 6 pots |
| Grow lamp | $220 | 3 | Light for six pots |
| Water barrel | $75 | 1 | Refills your can |
| Irrigation barrel | $350 | 1 | Waters your own pots within 3 m. Unlocks after your first sale to the buyer |
| Plant food | $40 | | Feeds 4 plants, for better quality |
| Drying rack | $250 | 2 | Holds 12 bunches |
| Packing table | $200 | 1 | Packs bunches into bags |
| Air filter | $300 | 1 | Cuts the smell nearby |
| Watering can | $30 | | Spare can |

Equipment comes packed. Equip it from the Equipment tab, place it with ++left-button++ and turn it with ++right-button++. To pick it up again, hold ++shift++ and press ++r++. That only works if it's empty, undamaged and not for sale. You can change the keys in the settings; these are the default ones.

## Strains

A strain is a kind of plant. Seeds come in packets of 3. Look at a pot and press ++r++ to choose which one to plant.

| Strain | Seeds | Grow time | Water | Bugs | Harvest | Good bag |
| --- | --- | --- | --- | --- | --- | --- |
| Quick Sprout | $25 | 2 min | Little | None | 2 bunches, 4 bags | $16 |
| Backyard Bush | $45 | 4.2 min | Little | Hardly any | 4 bunches, 8 bags | $28 |
| Lemon Drift | $90 | 6 min | Normal | Some | 3 bunches, 6 bags | $42 |
| Midnight Plum | $150 | 8.1 min | Normal | Some | 3 bunches, 6 bags | $62 |
| White Frost | $240 | 10.8 min | Lots | Lots | 3 bunches, 6 bags | $90 |

Grow times are under a lamp.

## From seed to money

1. Press ++e++ on a pot to fill it with soil and plant a seed.
2. Hold ++left-button++ with the watering can while looking at the pot. Aim for about 75%. Dry plants stop growing and soon die. Soaked plants suffer too. A full pot dries in about 4 minutes, sooner for thirsty strains.
3. Press ++e++ to pick off bugs.
4. Give it light. A lamp is fastest. Daylight is slower, a storm slower still, and indoors without a lamp is very slow. Rain waters plants outdoors.
5. Press ++e++ to harvest. Ready plants keep for 4 minutes, then lose quality. A plant in poor health gives one bunch less.
6. Press ++e++ to hang the bunches on a drying rack. Drying takes 90 seconds, 30 for Quick Sprout. Leaving them far too long lowers quality.
7. Pack them at the packing table and stay close. Each bunch makes 2 bags.
8. If you like, roll bags into joints or blunts. One bag makes one, at the same quality and price.
9. Sell.

You can carry 40 bunches, bags and rolls in all.

### Quality

Good care gets a plant to 85%. Plant food adds 15% once it's past the seedling stage.

| Grade | Quality |
| --- | --- |
| Rough | Under 45% |
| Decent | 45% and up |
| Good | 70% and up |
| Top shelf | 90% and up, sells for 15% extra |

## Selling

**To the buyer.** Find them and press ++e++ to sell every bag and roll. The buyer moves every 10 minutes, and waits if players are close. You get a message saying where they are, and the Market tab shows how far. They won't deal while police are nearby.

Each bag of one strain that anybody sells lowers its price by 1.5%, down to 40% of normal. It recovers within 15 minutes. So grow something others aren't selling.

**To players.** Put a parcel down (from the On you tab, or with a bag in your hand press ++left-button++), then type `/price <amount>`. You can have 8 parcels lying.

## Smoking

Press ++left-button++ with a joint or blunt, or type `/smoke [kind]`. For a while you heal and take up to 20% less damage from players, then you get hungry. Better strains heal more and last a little longer. You can have one going at a time.

## What others can do

!!! warning "Smell"
    Flowering plants, racked bunches and parcels add up to a smell. A few big plants together are enough. People notice it through walls from about 13 m, police from about 33 m. An air filter close by cuts it to 35%. Your screen tells you when people can smell your plants.

- **Police** press ++e++ on your plant, rack or parcel to seize it, or break it. They're paid 30% of its value and you become wanted for growing weed.
- **Arrest** takes all the weed you carry. Packed equipment and seeds stay yours.
- **Thieves** can harvest ripe plants, take dry bunches off racks, pick up parcels and switch off your lamps and filters.
- **Dying** drops all your weed in parcels. Ownerless parcels vanish after 10 minutes.

Pack up your equipment before you change job, or you may lose it. See [police](../play/police.md) and [crime](../play/crime.md).

!!! tip "Grow smart"
    Start with Backyard Bush: it forgives mistakes. Keep an air filter near your plants and hide the room from passers-by.

## For server owners

Superadmins place buyer spots with the toolgun's **Setup** list (**Weed buyer**) or with `/weedspot [name]`, and remove them with `/weedspotremove`. A buyer can roam between spots or always stand in one. Up to 64 spots.

Rp Downtown comes with spots already. On other maps, place some. Grow time, water, drying, prices, carry limit, smell and seizure pay are on the Addons page. See [addon settings](../reference/addon-settings.md).
