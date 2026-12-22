# Keeping a DorkRP server's data in PostgreSQL

Without any of this, a server saves players and settings as files. That's fine for one server. With a database, several
servers can share the same players, money, ranks, bans and settings.

s&box doesn't let a game talk to a database itself, only make web requests. So a small program, the bridge, runs beside
the server: the game talks to the bridge, and the bridge talks to PostgreSQL.

```
game server  --http, same machine-->  bridge  -->  PostgreSQL
```

- Servers on the **same database** share everything, except which map they're on and money held by running contracts.
- Servers on **different databases** have nothing to do with each other, even on the same PostgreSQL.
- A player is on one server at a time. Joining a second one is refused until the first has let them go.

## 1. The database

It's been tested with PostgreSQL 17. On Debian or Ubuntu:

```sh
sudo apt install postgresql
sudo -u postgres createuser --pwprompt dorkrp
sudo -u postgres createdb --owner=dorkrp dorkrp
```

The tables are made the first time the bridge connects.

## 2. The bridge

It needs the ASP.NET Core 10 runtime (`aspnetcore-runtime-10.0`). Build it on any machine with the .NET 10 SDK, from this folder:

```sh
dotnet publish -c Release -o publish
```

Copy `publish` to `/opt/dorkrp-bridge` on the server, and make a user for it:

```sh
sudo useradd --system --no-create-home dorkrp-bridge
```

Put the settings in `/etc/dorkrp-bridge.env`. Make the token with `openssl rand -hex 32`:

```ini
DORKRP_DATABASE=Host=127.0.0.1;Database=dorkrp;Username=dorkrp;Password=the database password
DORKRP_TOKEN=at least 24 characters
DORKRP_LISTEN=http://127.0.0.1:8080
```

```sh
sudo chown root:root /etc/dorkrp-bridge.env
sudo chmod 600 /etc/dorkrp-bridge.env
```

And `/etc/systemd/system/dorkrp-bridge.service`:

```ini
[Unit]
Description=DorkRP database bridge
After=network-online.target postgresql.service
Wants=network-online.target

[Service]
User=dorkrp-bridge
EnvironmentFile=/etc/dorkrp-bridge.env
WorkingDirectory=/opt/dorkrp-bridge
ExecStart=/usr/bin/dotnet /opt/dorkrp-bridge/DorkRPBridge.dll
Restart=always
NoNewPrivileges=true
ProtectSystem=strict
ProtectHome=true
PrivateTmp=true

[Install]
WantedBy=multi-user.target
```

```sh
sudo systemctl daemon-reload
sudo systemctl enable --now dorkrp-bridge
journalctl -u dorkrp-bridge -f
```

It should say "The database is ready".

## 3. The game server

To run the server itself as a service that keeps itself up to date, see `Server/README.md`.

Type `rp_database` in the server's console. It says where `database.json` goes. Put this in it, and restart the server:

```json
{
  "Url": "http://127.0.0.1:8080",
  "Token": "the same as DORKRP_TOKEN",
  "Server": "main"
}
```

The first server to start on an empty database copies its own files into it. Those files stay, but aren't used any more.

From then on `rp_database` says how the connection is doing.

### More servers on the same database

Every server needs **its own name** in `Server`. If two have the same one, the older stops saving and says so.

Servers that run from the same folder also share `database.json`, so give them their name when starting: `+rp_server second`.

A server on another machine gets its own bridge there, with `Host=` set to the database's address. That way the only thing
on the network is PostgreSQL's own connection; add `SSL Mode=VerifyFull` to `DORKRP_DATABASE` if that network isn't private.

### Ports

On the same machine s&box only allows web requests to ports 80, 443, 8080 and 8443. Any other port, or an address on a
private network, needs the server started with `-allowlocalhttp`.

## What happens when something stops

| | |
|---|---|
| The database is away when a server starts | The server waits, and nobody can join until it's there. Otherwise everyone would start again as new. |
| It goes away during play | The game goes on. Changes are kept and sent once it's back. People can't join meanwhile. |
| The server shuts down while it's away | What's left goes in `database/unsaved.<server>.json`, and is saved at the next start. |
| A server crashes | Its players can join another after a minute. At most the last few seconds are lost. |

## Good to know

- **Updating**: take a new bridge along with a new version of the game. Since the bridge of December 2026 videos are only read from the database
  when somebody plays one; with an older one the game still works, but loads all of them when it starts.
- **Back up** with `pg_dump`, for example every night: `pg_dump -Fc dorkrp > dorkrp.dump`.
- **Changing things by hand**: money and the like are in `dorkrp_players`. Only change people who are offline, since a
  server saves over the ones it has. Their locks are in `dorkrp_locks`.
- **Going back to files**: take `database.json` away. The server then uses its files from before the move; nothing is copied back.
- **Security**: the token is as good as full access to the data. Don't open the bridge's port to the internet. Everything
  players type is passed to PostgreSQL as values, never as part of a query.

## Tests

`tests/bridge.test.mjs` runs against a real bridge and an **empty database of its own**, which it fills with junk. What it needs is at the top of the file.
