---
icon: lucide/upload
description: Put your addon on the Steam Workshop, update it, and make one with its own models and sounds.
---

# Publishing

On the Workshop, every server owner can find your addon and install it with a few clicks. Go through the [checklist](security.md#before-you-publish) first.

## Put it on the Workshop

1. Host a game yourself, with your addon in your own `addons` folder. The **Publish** button isn't there on a dedicated server.
2. Fill in `addon.json`: a title, your name and a description that says what players get.
3. Open ++tab++, **Server setup**, **Addons**, and press **Publish** next to your addon.
4. s&box opens its own window. Check the title, the description and the picture there, and publish.

Your scripts and `addon.json` go along, and nothing else. Settings somebody chose, saves and other files in the folder stay with you.

!!! warning "Everybody can read it"
    That goes for `.server.csx` files too. They stay secret from the players on a server, not from whoever downloads your addon.

## Update it

Change it, try it, and press **Publish** again. It goes to the same Workshop item.

Servers get the new version when they start, and when somebody presses **Reload** on the Addons page. A dedicated server also looks for updates every few minutes.

So a published addon can be in use by people you've never met. When you change it:

- Keep ids and the names of settings, classes and saved properties. See [Saving](saving.md#when-your-class-changes) for how to change what's saved.
- Try the new version on a server with old saves.
- Say in the change notes what owners have to do, if anything.

## How others install it

They open **Server setup**, **Addons**, **Workshop**, search for it or paste its link, and press install. [Addons, for server owners](../server/addons.md) explains that side.

Good descriptions say three things: what players can do with it, what an owner has to do first (such as placing something on the map), and which other addon it needs, if any.

## An addon with its own files

A script addon is only text. For your own models, sounds or textures, make an **addon project** in the s&box editor:

1. Create a new project of the kind addon, with DorkRP (`flyinglizard.dorkrp`) as its parent game.
2. Put your scripts and your files in it. The classes are the same as in this guide, and your scripts can load your models and sounds by their path.
3. Publish it from the editor.

Those go into a server through Steam, not through the Addons page:

- **Hosting from your own game:** subscribe to it on the Workshop, then start the server again.
- **Dedicated server:** put its number in `config/workshop.json`, like `[3456789012]`, and start the server again.

If all you need is a few models that are already on [sbox.game](https://sbox.game), you don't need any of this: see [Models, sounds and pictures](looks.md#models).
