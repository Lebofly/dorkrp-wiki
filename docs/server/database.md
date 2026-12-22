---
icon: material/database
description: Keep players, money, ranks and bans in PostgreSQL so several servers can share them.
---

# Database

By default a server keeps everything in files. With a database, several servers share players, money, ranks, bans and settings.

s&box games can only make web requests, so a small program called the bridge runs beside the game server and talks to PostgreSQL for it.

```mermaid
flowchart LR
    A[Game server] -->|web requests| B[Bridge]
    B --> C[(PostgreSQL)]
```

!!! note "The files this page uses"
    [Download the bridge](https://lebofly.github.io/dorkrp-wiki/downloads/dorkrp-bridge.tar.gz), or [read its code on GitHub](https://github.com/Lebofly/dorkrp-wiki/tree/main/Bridge) first. Step 2 below downloads it for you.

## What's shared

Servers on the same database share everything except which map they're on and money held by running contracts. A player can be on one server at a time. Servers on different databases share nothing.

## Set up PostgreSQL

Tested with PostgreSQL 17.

```
sudo apt install postgresql
sudo -u postgres createuser --pwprompt dorkrp
sudo -u postgres createdb --owner=dorkrp dorkrp
```

The tables are made on the first connection.

## Set up the bridge

1. Install the `aspnetcore-runtime-10.0` package. To build the bridge you also need the .NET 10 SDK.
2. Download the bridge, build it and copy it into place:

    ```
    curl -fsSL https://lebofly.github.io/dorkrp-wiki/downloads/dorkrp-bridge.tar.gz | tar -xz
    cd Bridge
    dotnet publish -c Release -o publish
    sudo cp -r publish /opt/dorkrp-bridge
    sudo useradd --system --no-create-home dorkrp-bridge
    ```

3. Make a secret of at least 24 characters:

    ```
    openssl rand -hex 32
    ```

4. Create `/etc/dorkrp-bridge.env`:

    ```
    DORKRP_DATABASE=Host=127.0.0.1;Database=dorkrp;Username=dorkrp;Password=your database password
    DORKRP_TOKEN=your secret
    DORKRP_LISTEN=http://127.0.0.1:8080
    ```

5. Make it private with `sudo chown root:root /etc/dorkrp-bridge.env` and `sudo chmod 600 /etc/dorkrp-bridge.env`.
6. Create `/etc/systemd/system/dorkrp-bridge.service`:

    ```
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

7. Start it:

    ```
    sudo systemctl daemon-reload
    sudo systemctl enable --now dorkrp-bridge
    journalctl -u dorkrp-bridge -f
    ```

    Wait for "The database is ready".

## Point the game at it

1. In the server console, type `rp_database`. It shows where `database.json` goes.
2. Write the file:

    ```json
    {
      "Url": "http://127.0.0.1:8080",
      "Token": "your secret",
      "Server": "main"
    }
    ```

3. Restart the server.

The first server to join an empty database copies its own files into it. The files stay, but aren't used.

Each server needs its own name in `Server`, up to 60 characters. If two share a name, the older one stops saving and tells players it has to be restarted. Servers that use the same folder share `database.json`, so start the second with `+rp_server second`.

A server on another machine gets its own bridge there, with `Host=` set to the database's address. Add `SSL Mode=VerifyFull` if the network between them isn't private.

!!! warning "Keep the bridge private"
    The token gives full access to your data. Don't open the bridge's port to the internet.

s&box only lets a game reach its own machine on ports 80, 443, 8080 and 8443. Another port, or a private network address, needs the start option `-allowlocalhttp`.

## When something fails

| What happens | What the game does |
|---|---|
| The database is away at start | The server waits. Nobody can join. |
| It goes away during play | The game carries on and sends changes later. Nobody new can join. |
| The server stops while it's away | Changes are kept in a file and saved at the next start |
| The server crashes | Players can join another server after a minute. At most the last few seconds are lost. |

The message "The Token in database.json isn't the bridge's." means the two secrets don't match.

## Looking after it

- Back up with `pg_dump -Fc dorkrp > dorkrp.dump`.
- When a new game version arrives, take the matching bridge too.
- Money is in the `dorkrp_players` table. Only change players who are offline.
- To stop using the database, remove `database.json` and restart. The server goes back to the files it had before. Nothing is copied back.
