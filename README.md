# DorkRP Wiki

The text of the wiki of [DorkRP](https://sbox.game/flyinglizard/dorkrp), a city roleplay game for s&box.

**Read it at <https://lebofly.github.io/dorkrp-wiki/>**

## The other folders

- `Server/` has the scripts that run a DorkRP server on Linux and keep it up to date: [how to use them](https://lebofly.github.io/dorkrp-wiki/server/linux/).
- `Bridge/` is the program that keeps a server's data in PostgreSQL: [how to set it up](https://lebofly.github.io/dorkrp-wiki/server/database/).

The site has both as a download. They're copied from the game's project, so open an issue for a change instead of editing them here.

## Changing a page

Every page is a Markdown file in `docs/`. The pencil at the top of a page on the site opens it here, ready to edit. What's pushed to `main` is on the site a minute or two later.

To see it on your own computer first:

```
pip install zensical
zensical serve
```

- A new page also needs a line in `nav` in `zensical.toml`.
- The build stops at a link that goes nowhere. `zensical build --clean --strict` finds them.
- The pages in `docs/reference/` are made from the game's code by a script, so a change to one of those is lost the next time it runs. Open an issue instead.

The code samples in `docs/addons/` with a file name above them are complete scripts that load in the game. Feel free to use them in your own addons.
