---
icon: material/translate
description: Which languages DorkRP speaks, and how to add or change a translation on your server.
---

# Languages

DorkRP comes in English and German. Each player sees their own game language if there's a translation for it. You can add more.

## Settings

Both are in the **Server** group of the settings.

| Setting | What it does |
|---|---|
| Server language | Used for players whose own language has no translation. Give a code such as `de` or `fr`. |
| Everyone sees that language | Gives every player the server language |

## Translate into another language

1. Open the menus you want translated, so the game notes their text.
2. As superadmin, type `/langdump <code>`, such as `/langdump fr`.
3. Find `lang/<code>.missing.json` in the [data folder](files.md).
4. Fill in the translations and save it as `lang/<code>.json`.
5. Type `/langreload`.

Run `/langdump` again later to collect more text. It keeps what it found before.

## The file

It's a JSON object, with the English sentence on the left and your translation on the right:

```json
{
  "Nobody is banned.": "Personne n'est banni."
}
```

Keep markers such as `{0}` and `{1}` in your translation. The game puts names and numbers there.

| Limit | Value |
|---|---|
| Entries per file | 4,000 |
| Characters per entry | 600 |

A file for a region, such as `pt-br`, adds to the file for the language (`pt`). An `en.json` file lets you reword the English.

Your files are sent to players, so don't put anything private in them.
