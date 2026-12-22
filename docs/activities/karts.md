---
icon: material/go-kart
description: How to race at the indoor kart track, what it costs and what happens to the money.
---

# Indoor karts

An indoor kart track, reached through a door in town. Every driver pays the same to enter and the winner takes the lot. All numbers here are the defaults, which a server owner can change.

![Karts racing on the indoor track](../images/gokarts.jpg){ loading=lazy }

## Join a race

1. Find the door with the **Indoor karts** sign and press ++e++ on it. On Rp Downtown, it's marked **Go karting** in your phone's Map app.
2. In the hall, press ++e++ on the sign-up desk.
3. If you're first, choose the laps, the price and how many drivers to wait for. If somebody already set the race up, you pay their price and join.
4. You're given a colour. Stay in the hall.
5. Once enough drivers have signed up, a countdown starts and the whole server is told in chat.
6. Get into your kart on the grid and wait for the five red lights to go out.

| Setting of a race | Starts at | Range |
| --- | --- | --- |
| Price to enter | $50 | Free up to $1,000 |
| Laps | 3 | 1 to 10 |
| Drivers needed | 2 | 1 to 8 |

| Timing | Time |
| --- | --- |
| Countdown once enough drivers are in | 60 seconds |
| Countdown when all 8 places fill | 6 seconds at most |
| Time for the others to finish after the winner | 30 seconds |
| Longest race if nobody finishes | 6 minutes |

To leave before the race, press ++e++ on the desk again. You get your money back.

## Driving

Keys can be changed in the game's settings.

| Key | What it does |
| --- | --- |
| ++w++ / ++s++ | Accelerate / brake and reverse |
| ++a++ / ++d++ | Steer |
| ++space++ | Handbrake. Hold it with the accelerator to drift |
| ++c++ | Switch between the driver's view and a view from behind |
| ++r++ | Put your kart back on the track (or type `/kartback`) |
| ++left-button++ | Honk |
| ++e++ | Get back into your kart |

Your kart is also put back by itself if you leave the track, tip over or sit stuck against a barrier. Nothing hurts you while you're at the wheel.

!!! warning "Stay in your kart"
    During the race you have 7 seconds to get back in. After that you're out and your money stays in the pot. On the grid you can get out once and get back in. Get out a second time and you leave the race, with your money back.

## Money

The winner is paid the whole pot the moment they cross the line.

| What happens | Your money |
| --- | --- |
| Before the lights go out: you pull out, leave the hall or the server, are downed, die or are arrested | You get it back |
| You give up during the race: leave the server, die, are downed, get arrested or stay out of your kart | It stays in the pot |
| Everybody else gives up | The last driver wins the pot |
| Everybody gives up at once | All get their money back |
| Nobody finishes in time | Drivers still in get theirs back and split what the others left |
| The server stops or the race is called off before anybody wins | The same: nobody still in loses money |

If there's nobody left to race against on the grid, the race is called off and you get your money back.

## Tips

- Drift through corners with ++space++ and the accelerator, then let go for a small burst of speed.
- Only the track counts towards your lap. Short cuts and dropping from the bridge don't move you forward.
- Your fastest lap goes on the **Fastest kart lap** leaderboard.
- Shops don't deliver to the kart hall.
- The hall has its own music. The Music slider in s&box's settings changes how loud it is.

## For server owners

The entrance on `thieves.rpdowntown3t` is already placed. On any other map a superadmin has to place one, or nobody can get to the hall.

- Use the **Kart entrance** tool: ++tab++, Server setup, Map, or the toolgun's Setup list. Aim at a wall to put the door against it, or at open ground to stand it on its own. There is one per map, so placing it again moves it.
- `/kartdoor` places it where you're looking, without a preview.
- `/kartstart` starts the race with whoever has signed up, even one person.
- `/kartstop` calls off the race. Drivers still in don't lose money.
- `/kartrebuild` builds the hall again.

`/kartstart`, `/kartstop`, `/kartdoor` and `/kartrebuild` are for superadmins. Prices, laps, drivers and times are in [Addon settings](../reference/addon-settings.md).
