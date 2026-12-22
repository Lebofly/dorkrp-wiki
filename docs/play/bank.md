---
icon: material/bank
description: Bank accounts, ATMs, transfers, interest and the banker job in DorkRP.
---

# Bank

Your bank account holds money apart from the cash you carry. Money in it is safe and earns interest.

The numbers on this page are the defaults. A server owner can change them.

## What's safe

| Happens to you | Your bank balance |
| --- | --- |
| You die | Stays as it is. |
| You're arrested | Stays as it is. |
| Taxes are collected | Stays as it is. |
| You leave the server | Saved for next time. |

Cash on you isn't the same as money in the bank. See [Money](money.md) for ways to earn it.

## Paying in and taking out

Cash only goes in and out at an ATM, a cash machine in a wall. The server owner decides where they are. Your phone's [Map](phone.md#map) shows them.

1. Walk up to an ATM and press ++e++. (Keys can be changed.)
2. Choose **Take money out** or **Pay money in**.
3. Press an amount ($50, $100, $500, $1,000 or **All of it**), or type your own and press the button beside it.

You can't use your account while you're dead, badly hurt, asleep, frozen, handcuffed or under arrest.

## Sending money

You can send money from your account to anybody in the city, from anywhere.

1. Open **Bank** on your [phone](phone.md).
2. Press the person.
3. Type the amount and press **Send**.

You can also open somebody in Contacts and press **Send money**. They're told who sent it.

## Interest

Interest is money the bank adds to your account for leaving it there.

| | Default |
| --- | --- |
| Rate | 1% of your balance each time |
| How often | Every 15 minutes |
| Most per payment | $1,000 |
| Highest rate a banker can set | 6% |

- It goes straight into your account, rounded down to whole dollars.
- You only get it while you're on the server and not [away](world.md).
- Everyone is paid at the same moment. The ATM and the Bank app show the rate and the time left.

With $5,000 saved at 1%, you get $50 each payment.

## The banker

Banker is a job that sets the interest rate for the whole city. There's room for one, and you have to be voted in. See [Jobs](jobs.md).

The banker sets the rate in either of these ways:

- At an ATM, under **Interest rate**, press **-** or **+** and then **Set**.
- In chat, type `/rate <percent>`, for example `/rate 2.5`.

The rate can be anything from 0% to the server's highest. The city is told when it goes up or down, and it can only be changed every 10 seconds. When the banker leaves the job, the rate goes back to the server's own. While there's no banker, admins can change that one.

## History

The ATM shows your latest movements under **Latest**, and the Bank app under **Recent**: money paid in, taken out, sent, received, interest and share trades. It keeps the last 20 since you joined.

`/balance` in chat tells you what's in your account.

## Other things that use your account

- [Stocks](stocks.md) are bought from your account and sold back into it.
- [Skills](skills.md) use your cash first and take the rest from your account.
