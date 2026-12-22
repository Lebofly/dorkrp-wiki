---
icon: material/monitor-dashboard
description: Design your own screens with pages and buttons, and wire them up.
---

# Custom screens

A custom screen is one you design yourself: a food menu, a control panel, a vote. It has pages, pictures and buttons people press with ++e++. The names you give things become ports you can wire. Numbers are the defaults.

For a screen that only shows a number or some text, the plain **Screen** part in [Wiring parts](parts.md) is simpler.

## Putting one up

1. Hold ++q++, open **Tools** and pick **Custom screen**.
2. Choose a design: a ready made one, one of yours, or **New**.
3. Set **Width** and **Height**, then ++left-button++ a wall, floor or table.

With the tool, ++left-button++ on a screen that's already up gives it your chosen design, ++right-button++ opens it in the designer, and ++r++ copies its design so your next screen gets it.

## Ready made designs

| Design | What it has | Ports to wire |
| --- | --- | --- |
| Food menu | Food and drinks pages with buy buttons | Out: **Burger**, **Pizza**, **Cookies**, **Soda**, **Apple**, **Banana** |
| Control panel | Switches, a level bar and a help button | Out: **Lights**, **Door**, **Music**, **Alarm**, **Level**, **Help** |
| Vote | Three choices with a count | Out: **Rock**, **Dance**, **Jazz** |
| Front desk | Open or closed message, bell and visitor's name | In: **Open**. Out: **Bell**, **Visitor** |

For the food menu, wire each output to the **Give** of a [stock box](shops.md) holding that food.

## The designer

The left side lists pages and what's on the current page. The middle shows the screen. The right side changes what you've picked.

1. Add something: **Text**, **Button**, **Picture**, **Icon**, **Box** or **Bar**.
2. Drag it to move it, or drag its edges to resize it. Hold ++shift++ to move freely.
3. Set its words, colours and what pressing it does.
4. Press **Try it** to press the buttons. Nothing is sent or paid.
5. **Save** it to keep it, then **Use this design** or **Put on the screen**.

| Key | Does |
| --- | --- |
| Arrow keys | Nudge |
| ++delete++ | Remove |
| ++ctrl+z++, ++ctrl+y++ | Undo, redo |
| ++ctrl+d++ | Copy the picked thing |

Saved designs are files on your own computer, so you have them on every server.

## Names become ports

Write a name in curly brackets in any text, such as `{Stock} left`, and the screen shows the value of the port called Stock.

- A name a button sends to becomes an **output**.
- Any other name that's shown or checked becomes an **input**. Wire a value into it.
- Port names use letters, digits, spaces, dashes and underscores, up to 24 characters.

The designer lists the ports under the screen as **Takes** and **Gives**.

Every screen also has these:

| Port | Kind | What it does |
| --- | --- | --- |
| **Page** | Input | Go to a page by number or name |
| **Reset** | Input | A pulse clears what was picked and goes to page 1 |
| **Off** | Input | Dark while on |
| **Page** | Output | The number of the page showing |
| **By** | Output | Who pressed last |

## Buttons and actions

Anything but a bar can be pressed. Pick what happens:

| Action | What happens |
| --- | --- |
| Opens a page | Everyone sees that page |
| Sends a pulse | The port pulses |
| Turns on and off | The port switches, and the button lights while on |
| Picks a value | The port gets the value. Buttons sharing a port make a choice, with the chosen one lit |
| Counts up or down | Adds the amount (use -1 to take away). Never below 0 |
| Asks them to type | What they type comes out of the port |
| Takes money | They pay you, then the port pulses |

Tick **Only you and your buddies** to stop others pressing something.

!!! warning "Typed answers can be shown"
    The owner of a screen can display what you type. Don't type anything private.

### Taking money

Set the **Price**, and wire the button's port to something, such as **Give** on a stock box. An unwired pay button doesn't sell.

- It won't sell while every stock box behind it is empty.
- Nobody can pay just after the design or the button changes, so no one pays for something they didn't see.
- You can press your own pay buttons for free.

See [Shops](shops.md) for stock and price rules.

## Showing things only sometimes

Fill in **Only there while** with a port name.

| Write | Shown while |
| --- | --- |
| `Open` | Open is on |
| `!Open` | Open is off |
| `Size=Large` or `Size!=Large` | It is, or isn't, that |
| `Stock>0` or `Stock<5` | The number is more or less |

A **Bar** shows a port as a filled strip. Set what counts as full.

## Limits

| Thing | Most |
| --- | --- |
| Pages | 8 |
| Things on a page | 40 |
| Ports each way, from names | 24 |
| Screen size | 120 wide by 80 high |
| Your screens | 8, moderators 10 |

A very busy design can be too big to use. The designer shows how full it is.

Each player only sees the nearest 12 custom screens facing them. To change that on your own computer, set the console command `dorkrp_screens` from 0 to 40.
