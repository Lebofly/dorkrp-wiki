---
icon: lucide/briefcase
description: Every job in DorkRP, with its pay, its places and what it starts with.
---

# Jobs

All 19 jobs, the way they are on a new server. An owner can change every one of them and add their own: see [Jobs and shop](../server/jobs-and-shop.md). How getting a job works is on [Jobs](../play/jobs.md).

The **id** is what commands and addons call it.

## Citizens

### Resident

You live here. Find a home, find work, or find trouble.

| Pay | Places | Id |
|---|---|---|
| $45 a payday | no limit | `citizen` |

### Medic

Keep the neighbourhood on its feet. Your medkit patches up other people, or you. Charge what you think a life is worth.

| Pay | Places | Starts with | Id |
|---|---|---|---|
| $45 a payday | 3 | Medkit | `medic` |

### Street Chef

Hungry people pay. Buy a microwave, pick a busy corner and sell hot food before somebody starves.

| Pay | Places | Id |
|---|---|---|
| $45 a payday | 2 | `chef` |

### Fisher

Starts with a rod, has better luck than most and gets a better price at the fish market. Quiet work, until something big takes the hook.

| Pay | Places | Starts with | From | Id |
|---|---|---|---|---|
| $35 a payday | 4 | Fishing rod | [Fishing](../activities/fishing.md) | `fisher` |

### Miner

Start with a pickaxe and an easier aim on rich spots. Follow the pickaxe guide to a vein, then sell or refine your haul.

| Pay | Places | Starts with | From | Id |
|---|---|---|---|---|
| $35 a payday | 6 | Pickaxe | [Mining](../activities/mining.md) | `miner` |

### Security Guard

Shops, parties, printers: somebody has to stand by the door. Agree a wage with your client. You can stun people, but only the police can arrest them.

| Pay | Places | Starts with | Id |
|---|---|---|---|
| $54 a payday | 3 | Stun Baton | `guard` |

### Vault Fitter

Sell people peace of mind. Put safes in their homes and vault doors in their doorways, ask what you like for it, and keep the difference.

| Pay | Places | Starts with | From | Id |
|---|---|---|---|---|
| $55 a payday | 2 | Tape measure | [Vaults and safes](../activities/vaults.md) | `vaultseller` |

### Arms Trader

The only person in town who can order guns by the crate. Rent a shop and set your prices. Checking a buyer's licence is up to you.

| Pay | Places | Id |
|---|---|---|
| $45 a payday | 2 | `trader` |

### Card Dealer

Booster packs are your trade. You get them cheaper than anyone, loose or by the box. Sell them by hand, from a box on your counter, or fill a vending machine. Show off what you've pulled, and swap or sell single cards by trading.

| Pay | Places | Id |
|---|---|---|
| $45 a payday | 2 | `carddealer` |

### Drifter

No address, no wage, no boss. Put out a tip jar, build a shack from scrap and live on other people's kindness.

| Pay | Places | Id |
|---|---|---|
| none | 5 | `drifter` |


## City

### Officer

Enforce the mayor's laws. Use /wanted to name a suspect and /warrant before you ram their door. One baton arrests, one releases, one only stuns. Handcuffs hold a suspect while you sort it out.

| Pay | Places | Starts with | Armour | Gun licence | Vote | Id |
|---|---|---|---|---|---|---|
| $65 a payday | 4 | Arrest Baton, Release Baton, Stun Baton, Handcuffs, Battering Ram, Search Kit, USP Pistol | 50 | yes | the city has to agree | `police` |

### Police Captain

Promoted from the ranks to run the station. Set the plan with /agenda, place the cells with /jailpos and sign warrants. With no mayor in office, the city is yours to run.

| Pay | Places | Starts with | Armour | Gun licence | First | Id |
|---|---|---|---|---|---|---|
| $75 a payday | 1 | Arrest Baton, Release Baton, Stun Baton, Handcuffs, Battering Ram, Search Kit, M1911 | 50 | yes | be an Officer | `chief` |

### Mayor

You write the laws, sign the warrants, grant gun licences and can lock the whole city down. Stay alive: if you die, you're out of office.

| Pay | Places | Vote | Id |
|---|---|---|---|
| $85 a payday | 1 | the city has to agree | `mayor` |

### Banker

The whole city saves with you. Set the interest everyone earns, at any ATM or with /rate, and talk people into leaving their money where it's safe.

| Pay | Places | Vote | Id |
|---|---|---|---|
| $54 a payday | 1 | the city has to agree | `banker` |


## Underworld

### Crew Member

You're with the crew now. The boss says what happens tonight; you bring the lockpick. Don't talk to officers.

| Pay | Places | Starts with | Id |
|---|---|---|---|
| $45 a payday | 3 | Lockpick | `crew` |

### Grower

Start with a free growing kit. Place your equipment, tend your plants and sell the harvest. Keep the smell away from the police.

| Pay | Places | Starts with | From | Id |
|---|---|---|---|---|
| $40 a payday | 4 | Watering can | [Weed growing](../activities/weed.md) | `grower` |

### Crew Boss

You run the crew. Set the plan with /agenda and share out the takings. If one of yours gets locked up, your release baton gets them out.

| Pay | Places | Starts with | Id |
|---|---|---|---|
| $60 a payday | 1 | Lockpick, Release Baton | `crewboss` |

### Black Market Dealer

Brushes, madam? Only if there's an officer about. Order what the shops won't sell, and fetch it from a drop. Then meet your customer, walk with them to a quiet room, and open your case. You set the prices.

| Pay | Places | From | Id |
|---|---|---|---|
| $45 a payday | 2 | [Black market](../activities/black-market.md) | `blackmarket` |

### Contract Killer

People come to you with a name. Set your fee with /hitprice and decide which jobs to take. You're paid when it's done, not before, and nothing if you die or get caught first.

| Pay | Places | Starts with | Id |
|---|---|---|---|
| $45 a payday | 2 | Lockpick | `hitman` |
