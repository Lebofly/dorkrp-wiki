---
icon: material/storefront
description: Sell from your build with tills, stock boxes, vending machines, admission and payouts.
---

# Shops

With a few wiring parts your build can take money while you're elsewhere. This page shows how to sell things, charge people to get in and pay out prizes. Numbers are the defaults.

## The parts

| Part | What it does |
| --- | --- |
| **Till** | Takes money for you and pulses **Paid** |
| **Stock box** | Holds up to 12 things and gives one out for each pulse |
| **Vending machine** | A stock box and a till, already wired |
| **Payout** | Pays somebody from your wallet |

## A vending machine

The quickest shop.

1. Hold ++q++, open **Tools** and pick **Vending machine**.
2. Choose a size (Cabinet or Counter), a price from 1 to 20,000, a sign and a colour.
3. Click the floor or a table.
4. Fill it: drop your things on top of it, or hold a weapon and press ++e++ on it.

Customers press ++e++ on the till and pay. The goods come out of the hatch and belong to the buyer. The money goes straight to you.

A vending machine uses 2 of your wiring parts. It can be broken, and police with a Search Kit can confiscate it.

## A stock box and a till of your own

Build the two separately when you want the till at a counter and the stock out of reach.

1. Place a **Stock box** and fill it.
2. Place a **Till** and set its **Price**. Leave **Sells** empty to show the name of what's next in the box.
3. With the **Wire** tool, wire the till's **Paid** to the box's **Give**.

The till shows its state: the price, **SOLD OUT**, **CLOSED**, **NO PRICE** or **NOT WIRED**.

| Wire into the till | Effect |
| --- | --- |
| **Open** | Closed while off |
| **Price** | Sets the price |
| **Name** | Sets what it says it sells |
| **Stock** | Sold out at 0. Not needed with a stock box |

### Filling and emptying a stock box

- Anything you can pocket goes in, such as weapons, food, card packs and shipments. Money, props and wiring parts don't.
- A shipment is handed out one item at a time.
- Press ++e++ on your own box with empty hands to take something out.
- **Lock** stops it taking things in.
- **Only takes things called** limits it to names with that word in.
- If you remove the box, what's inside falls out.

### Buying from other people

Set **Pay strangers for things** above 0 and the box buys what others drop on it or sell to it, paying from your wallet. It shows "We pay" and the amount. It only buys while you're there to pay, and only things that don't have their own price on them. After you change the amount it waits 2 seconds before it buys.

## Price rules

- The tool's price goes up to 20,000. For more, look at the till and type `/price <amount>`, up to 1,000,000.
- After a price changes, nobody can buy for 2 seconds, so buyers never pay more than they saw.
- A wire on **Price** beats both.
- A till won't take money if it isn't wired, is closed, has no price, or every stock box behind it is empty.
- It won't sell if you've left the server, or the buyer can't afford it or isn't allowed to own the item.
- You can use your own till for free to test it. Pressing it also tells you how much you've sold.

`/price` also puts a price on an ordinary thing of yours, such as a weapon on the floor. Somebody who presses ++e++ on it buys it.

## Charging admission

1. Make a [fading door](tools.md) across your entrance.
2. Place a **Till** beside it, set the price and set **Sells** to something like "Entry".
3. Wire the till's **Paid** to the door's **Open**.

The door opens for as long as its "Open for" setting. For one of the building's doors, use a **Door control** and wire **Paid** to its **Open**.

!!! tip "Let one person in at a time"
    Anybody can walk through while the door is open. Keep the time short.

## Paying prizes

A **Payout** pays whoever set off the pulse on **Pay**, using your money.

| Setting | Meaning |
| --- | --- |
| **Pays** | The amount, unless a wire sets **Amount** |
| **Never more than** | The most for one payment, up to 100,000 (1,000) |

The player has to be within 500 units of it, you have to be on the server, and you need the money. **Paid** pulses when it works and **Failed** when it doesn't. When you set it off yourself it only tells you what it would have paid.

### A dice game

This one is also a ready made [station](stations.md) called Lucky six.

1. Place a till (price 50), a **Memory** set to Dice with a highest of 6, a **Formula**, a **Payout** (never more than 200) and a screen.
2. Set the formula to `if( a = 6, 200, if( a = 5, 50, 0 ) )`.
3. Wire it like this:

| From | To |
| --- | --- |
| Till **Paid** | Memory **Roll** |
| Memory **Out** | Formula **A** |
| Formula **Out** | Payout **Amount** |
| Memory **Rolled** | Payout **Pay** |
| Memory **Out** | Screen **Text** |

## Selling from a screen

A [custom screen](screens.md) button can take money too, so one screen can be a whole menu. Wire each button's port to a stock box's **Give**.
