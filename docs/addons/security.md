---
icon: lucide/shield-check
description: How players try to break an addon, how to stop them, and a checklist before anybody else runs it.
---

# Security and checklist

Somebody will try to get money out of your addon. They can change their own game, call your methods directly, and read every `.csx` that isn't a `.server.csx`. This page is what to do about that.

## Never trust a player's computer

Every `[Rpc.Host]` method can be called by anybody, at any time, as often as they like, with any values. A grey button or a closed window doesn't stop them. [Networking](networking.md#ask-the-server) has the five questions to ask in each one.

=== "Wrong"

    ```csharp
    [Rpc.Host]
    public static void Sell( RpPlayer player, int price )
    {
    	player.AddMoney( price, "sold something" );
    }
    ```

    Anybody can give anybody any amount of money.

=== "Right"

    ```csharp
    [Rpc.Host]
    public static void Sell()
    {
    	var player = RpPlayer.For( Rpc.Caller );
    	var shop = MyShop.Get();
    	if ( !player.IsValid() || shop == null || !RpWeapon.CanAct( player ) ) return;
    	if ( !shop.IsNear( player ) || !RpChat.Ready( player, "myshop.sell", 0.5f ) ) return;
    	// The server knows what they have and what it's worth.
    	var amount = shop.TakeGoods( player );
    	if ( amount > 0 ) player.AddMoney( amount, "sold something" );
    }
    ```

## Money

- **Take before you give.** `TryPay` first, then hand it over. Remove the item first, then pay for it.
- **Let the server know the price.** Never let the amount come along from a button.
- **Check the sign.** A negative amount turns a payment around.
- **Look at the ways it can end.** If your addon holds money for people, such as a stake or a deposit, it has to go somewhere when they leave, die or get arrested, when the thing breaks, when the addon is turned off and when the server crashes. Save who gave how much with `PlayerData` or `SharedData`, and give it back when the addon starts.
- **Pay once.** Mark it as paid before you pay.
- **Always give a reason.** `AddMoney( amount, "what for" )` puts it in the log, and that's how staff find out that something's wrong.

## Secrets

- Players can read a `.csx`, and all of their own `PlayerData`, and all `SharedData`. Showing it or not makes no difference.
- The answer to a puzzle, the next card or the winning number stay on the server until it's time.
- Rules and numbers players shouldn't know go in a `.server.csx`.
- When you publish on the Workshop, everybody can read the `.server.csx` too. Passwords, keys and web addresses with a key in them are **settings**, with nothing in them by default.

## What other players typed

- `RpChat.Clean( text, 80 )` before you save or show it.
- `Tokenize = false` on a `Label` that shows it, if you make your own panels.
- Limit how much of it there can be. A list that only grows ends up in somebody's save.

## Before you publish

- [ ] Every `[Rpc.Host]` method looks up who called with `Rpc.Caller`, or `FromHolder` in a held item, and checks distance, money and numbers again.
- [ ] Every `[Rpc.Broadcast]` has `NetFlags.HostOnly`.
- [ ] Every `[Sync]` has `SyncFlags.FromHost`.
- [ ] Commands for staff have `Needs`.
- [ ] Nothing in `PlayerData` or `SharedData` that players shouldn't read.
- [ ] `OnStopping` removes everything: things in the world, tools in people's hands, jobs. Turn it off in the middle of something and look.
- [ ] It works after a reload, after off and on, and for somebody who joins late.
- [ ] You tried it with a second player who isn't the host.
- [ ] Ids, class names and the names you give `PlayerData` and the others start with the name of your addon.
- [ ] There's no password or secret address in any script.
- [ ] What you don't have the rights to isn't in it.
