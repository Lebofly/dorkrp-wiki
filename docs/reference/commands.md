---
icon: lucide/terminal
description: Every chat command in DorkRP, for players and for staff.
---

# Commands

All 233 chat commands of the game and its bundled addons. Open the chat with ++enter++ and start with a `/`. Commands of an addon only work while that addon is on.

`<this>` is something you have to fill in, `[this]` you can leave out, and `a|b` means one or the other. For a player, part of their name is enough. In a game, **Help** in the ++tab++ menu lists the ones you can use.

## For players

### General

| Command | What it does |
|---|---|
| <code>/credits</code> | Who made this. |
| <code>/motd</code> | See the message of the day again. |
| <code>/partyinvite &lt;player&gt;</code> | Invite someone to your party. Makes one if you aren't in any. |
| <code>/partyleave</code> | Leave your party. |
| <code>/staff</code><br>also <code>/admins</code> | See which staff are on. |
| <code>/suicide</code><br>also <code>/kill</code> | End your own life. You respawn as after any death. |

### Chat

| Command | What it does |
|---|---|
| <code>/a &lt;text&gt;</code><br>also <code>/adminchat</code> | Talk to the staff. Only they can read it. To report a problem, start with @ instead. |
| <code>/advert &lt;text&gt;</code><br>also <code>/ad</code> | Advertise to the whole city. |
| <code>/broadcast &lt;text&gt;</code> | The mayor speaks to the whole city. The police captain can when there's no mayor. |
| <code>/channel &lt;0-100&gt;</code><br>also <code>/freq</code> | Tune your radio. Anyone on the same channel hears you. |
| <code>/g [group:] &lt;text&gt;</code><br>also <code>/group</code> | Talk to your group, or to people with your job. If you're in several, put the group's name first: /g police: text |
| <code>/looc &lt;text&gt;</code> | Out of character, to the people around you. |
| <code>/me &lt;action&gt;</code> | Describe what you're doing. |
| <code>/ooc &lt;text&gt;</code> | Out of character, to the whole server. // does the same. |
| <code>/party &lt;text&gt;</code><br>also <code>/p</code> | Talk to your party. It's on everyone's phone as well. |
| <code>/pm &lt;player&gt; &lt;text&gt;</code><br>also <code>/msg</code> | Private message. Put names with spaces in quotes. Admins can read these in the log. |
| <code>/r &lt;text&gt;</code><br>also <code>/reply</code> | Answer the last private message you got. |
| <code>/radio &lt;text&gt;</code> | Talk on your radio channel. |
| <code>/report &lt;text&gt;</code> | Tell the staff about a problem. Starting a message with @ does the same. Once you have a report open, it adds to that one. |
| <code>/roll [highest, 100]</code><br>also <code>/dice</code> | Roll a number where everyone nearby can see. |
| <code>/say &lt;text&gt;</code> | Talk to the people around you. Same as typing without a slash. |
| <code>/w &lt;text&gt;</code><br>also <code>/whisper</code> | Whisper to someone right next to you. |
| <code>/y &lt;text&gt;</code><br>also <code>/yell</code> | Shout so people further away can hear. |

### Roleplay

| Command | What it does |
|---|---|
| <code>/act [gesture]</code><br>also <code>/gesture</code>, <code>/emote</code> | Do a gesture. Do it again, or move, to stop. Without a name, lists them. |
| <code>/afk</code><br>also <code>/brb</code> | Mark yourself as away. You aren't paid, but keep your job. |
| <code>/beg [sign text]</code> | Drifters only: hold up a sign and ask for change. Again to stop. |
| <code>/dance</code> | Dance until you move. |
| <code>/handsup</code><br>also <code>/surrender</code> | Put your hands up. Drawing something puts them down. |
| <code>/idcard</code> | Look at your identity card, or change the name on it. |
| <code>/placebillboard &lt;heading&gt; // &lt;text&gt;</code><br>also <code>/billboard</code> | Put up a billboard in front of you. The part before // is the heading. |
| <code>/rpname &lt;new name&gt;</code><br>also <code>/name</code>, <code>/nick</code> | Change your roleplay name. |
| <code>/sit</code> | Sit on the ground. |
| <code>/sleep</code> | Lie down and sleep, or get up again. |
| <code>/spare [amount, $5]</code> | Give change to the nearest person begging. |
| <code>/type &lt;text&gt;</code> | Type a letter. // starts a new line. |
| <code>/wake</code><br>also <code>/wakeup</code> | Get up. |
| <code>/wave</code> | Wave. |
| <code>/write &lt;text&gt;</code> | Write a letter by hand. // starts a new line. |

### Money

| Command | What it does |
|---|---|
| <code>/balance</code> | See what you have in the bank. |
| <code>/cheque &lt;player&gt; &lt;amount&gt;</code><br>also <code>/check</code> | Write a cheque only one player can cash. |
| <code>/dropmoney &lt;amount&gt;</code><br>also <code>/moneydrop</code> | Drop cash on the ground. |
| <code>/give &lt;amount&gt;</code> | Hand money to the player you're looking at. |
| <code>/price &lt;amount&gt;</code><br>also <code>/setprice</code> | Put a price on something of yours you're looking at. 0 takes it off sale. |
| <code>/rate &lt;percent&gt;</code> | Set the interest the bank pays. For the banker, or staff while there isn't one. |
| <code>/stocks</code> | See what your shares are worth. |
| <code>/tip &lt;amount&gt;</code> | Put money in the tip jar you're looking at. |

### Jobs

| Command | What it does |
|---|---|
| <code>/demote &lt;player&gt; &lt;reason&gt;</code> | Start a vote to remove someone from their job. |
| <code>/job &lt;job or title&gt;</code> | Take a job by name or id. Anything else becomes your custom job title. |
| <code>/jobtitle [title]</code> | Set a custom job title, or leave it empty to clear it. |
| <code>/switchjob [player]</code><br>also <code>/switchjobs</code>, <code>/jobswitch</code> | Offer to swap jobs with the player you're looking at. |
| <code>/vote &lt;job&gt;</code><br>also <code>/votejob</code> | Start a vote to get a job that needs one. |
| <code>/votemayor</code> | Start a vote to be mayor. |
| <code>/votepolice</code> | Start a vote to join the police. |

### City

| Command | What it does |
|---|---|
| <code>/addagenda [group:] &lt;text&gt;</code> | Add a line to your group's agenda. |
| <code>/addlaw &lt;text&gt;</code> | Add a law. |
| <code>/agenda [group:] [text]</code> | Set what your group is doing. Empty clears it. If you write for more than one group, put its name and a colon first. |
| <code>/demotelicense &lt;player&gt; &lt;reason&gt;</code><br>also <code>/demotelicence</code> | Start a vote to take someone's gun licence away. |
| <code>/givelicense [player]</code><br>also <code>/givelicence</code> | Give a gun licence to someone next to you. |
| <code>/lockdown [reason]</code> | Order everyone indoors. |
| <code>/placelaws</code> | Put up a board showing the laws. Press use on a board to take it down. |
| <code>/removelaw &lt;number&gt;</code> | Remove a law by its number. |
| <code>/requestlicense</code><br>also <code>/requestlicence</code> | Ask the mayor, captain or an officer next to you for a gun licence. |
| <code>/resetlaws</code> | Go back to the founding laws. |
| <code>/revokelicense &lt;player&gt;</code><br>also <code>/revokelicence</code> | Take someone's gun licence away. |
| <code>/unlockdown</code> | End the lockdown. |

### Police

| Command | What it does |
|---|---|
| <code>/911 &lt;message&gt;</code><br>also <code>/cr</code> | Call the police. Only officers hear you. |
| <code>/addjailpos</code> | Add the spot you're standing on as a jail cell. |
| <code>/jailpos</code> | Make the spot you're standing on the only jail cell. |
| <code>/unwanted &lt;player&gt;</code> | Stop looking for someone. |
| <code>/unwarrant &lt;player&gt;</code> | Cancel a search warrant. |
| <code>/wanted &lt;player&gt; &lt;reason&gt;</code> | Tell the city you're after someone. |
| <code>/warrant &lt;player&gt; &lt;reason&gt;</code> | Ask for a warrant to search someone's property. |

### Property

| Command | What it does |
|---|---|
| <code>/addowner &lt;player&gt;</code><br>also <code>/ao</code> | Give someone a key to your property or vehicle |
| <code>/lock</code> | Lock the door or vehicle you're looking at |
| <code>/removeowner &lt;player&gt;</code><br>also <code>/ro</code> | Take back a key to your property or vehicle |
| <code>/title &lt;name&gt;</code><br>also <code>/doortitle</code> | Put a name on your property or vehicle |
| <code>/toggleown</code><br>also <code>/buydoor</code>, <code>/selldoor</code> | Buy or sell the property or vehicle you're looking at |
| <code>/unlock</code> | Unlock the door or vehicle you're looking at |
| <code>/unownalldoors</code><br>also <code>/sellalldoors</code>, <code>/unownall</code>, <code>/sellall</code> | Sell every door and vehicle you own |

### Shop

| Command | What it does |
|---|---|
| <code>/buy &lt;item&gt;</code> | Buy something by name: a gun, a machine, food, anything in the shop menu. |
| <code>/buyammo &lt;type&gt;</code> | Buy ammo. |
| <code>/buyfood &lt;food&gt;</code> | Buy food. |
| <code>/buyshipment &lt;weapon&gt;</code> | Buy a crate of weapons. |
| <code>/makeshipment</code> | Pack the dropped weapon you're looking at into a crate, or into your crate of the same weapon beside it. |
| <code>/splitshipment</code> | Split the shipment you're looking at into two. |

### Contracts

| Command | What it does |
|---|---|
| <code>/cancelhit</code> | Back out of the contract you're on. The client gets their money back. |
| <code>/hitprice &lt;amount&gt;</code> | Set what you charge for a contract. |
| <code>/requesthit &lt;target&gt; [killer] [price]</code> | Offer a contract to the killer next to you. Adding a price makes sure it hasn't changed. |

### Building

| Command | What it does |
|---|---|
| <code>/buddy [player] [physgun tools use damage]</code><br>also <code>/addbuddy</code> | Let someone touch your things. Name what they may do, or nothing for all of it. No player lists your buddies. |
| <code>/cleanupmine</code><br>also <code>/removeprops</code> | Remove everything you've built. |
| <code>/prop &lt;model&gt;</code><br>also <code>/spawnprop</code> | Spawn a prop in front of you. |
| <code>/shareprop &lt;player or all&gt; [physgun tools use damage]</code> | Share the prop you're looking at, and what it's joined to, with one player or everyone. |
| <code>/spawnitem &lt;item&gt;</code> | Make something from the shop for free. |
| <code>/spawnweapon &lt;weapon&gt;</code> | Give yourself a weapon for free. |
| <code>/unbuddy &lt;player or SteamId&gt;</code><br>also <code>/removebuddy</code> | Stop someone touching your things. |
| <code>/undo</code> | Take back the last thing you built. |
| <code>/unshareprop [player or all]</code> | Stop sharing the prop you're looking at, with one player or anybody. With all, stop sharing everything you own. |

### Admin

| Command | What it does |
|---|---|
| <code>/noclip [player] [on&#124;off]</code> | Fly through everything. Again to stop. Staff only, unless the server allows it for everyone. |

### Bank heist

| Command | What it does |
|---|---|
| <code>/heist</code> | What's in the bank's vault, and whether it can be robbed now. |

### Cards

| Command | What it does |
|---|---|
| <code>/cards</code> | Open your card album. |
| <code>/cardtrade &lt;player&gt;</code> | Ask somebody close by to trade cards with you. |

### Fishing

| Command | What it does |
|---|---|
| <code>/showfish</code> | Show the people around you the best fish in your bag. |

### Karts

| Command | What it does |
|---|---|
| <code>/kartback</code> | Put your kart back on the track. |

### Mayor

| Command | What it does |
|---|---|
| <code>/lottery &lt;ticket price&gt;</code> | Mayor: start a lottery with this ticket price. |

### Pool

| Command | What it does |
|---|---|
| <code>/poolmove</code> | Put your pool table somewhere else. Look at it first. |
| <code>/poolsell</code> | Sell your pool table back for half of what it costs. Look at it first. |

### Weapons

| Command | What it does |
|---|---|
| <code>/drop</code><br>also <code>/dropweapon</code>, <code>/weapondrop</code> | Drop the weapon you're holding, with its ammo. |
| <code>/pocket [number]</code> | Put away what you're looking at. With a number, take that item out again. |

### Weed

| Command | What it does |
|---|---|
| <code>/smoke [kind]</code> | Smoke a joint, blunt or bag of your weed. |

## For staff

The rank is the lowest one that can use it. Owners can give single powers to other ranks: see [Staff](../server/staff.md).

### Building commands

| Command | What it does | Rank |
|---|---|---|
| <code>/allowtool &lt;player&gt; &lt;tool, physgun or all&gt;</code><br>also <code>/unrestricttool</code> | Let a player use a tool again. all gives everything back, the physgun too. | Moderator |
| <code>/blockprop [model]</code> | Block a model, or the prop you're looking at, and remove every copy of it. | Superadmin |
| <code>/buildrule &lt;tool, category or setting&gt; &lt;value&gt;</code><br>also <code>/buildrules</code> | Change what players may build. | Superadmin |
| <code>/freezeprops</code> | Freeze every loose prop on the map. | Moderator |
| <code>/maxpropsize &lt;units&gt;</code> | The longest a prop may be, in units. 0 for no limit. | Superadmin |
| <code>/restricttool &lt;player&gt; &lt;tool, physgun or all&gt;</code> | Stop a player using a tool. all is every toolgun tool; the physgun goes by its own name. | Moderator |
| <code>/unblockprop &lt;model&gt;</code> | Take a model off the block list. | Superadmin |

### Admin commands

| Command | What it does | Rank |
|---|---|---|
| <code>/addmoney &lt;player&gt; &lt;amount&gt;</code> | Give a player money from nowhere, or take it with a minus. | Admin |
| <code>/addspawn &lt;job&gt;</code> | Add where you're standing to a job's spawn points. | Admin |
| <code>/adminjail &lt;player&gt; [time] [small&#124;normal&#124;big]</code><br>also <code>/ajail</code> | Build an admin jail around someone where they stand. Again to let them out. | Moderator |
| <code>/admintell &lt;player&gt; &lt;text&gt;</code> | Show a message across someone's screen. | Moderator |
| <code>/admintellall &lt;text&gt;</code> | Show a message across everyone's screen. | Admin |
| <code>/announce &lt;text&gt;</code> | Announce something to the whole server, on screen and in chat. | Admin |
| <code>/armor [player] &lt;amount&gt;</code><br>also <code>/armour</code> | Set someone's armour. Leave the name out for yourself. | Admin |
| <code>/arrest &lt;player&gt; [seconds]</code> | Jail someone, wherever they are. | Admin |
| <code>/ban &lt;player or SteamId&gt; &lt;time&gt; [reason]</code> | Keep someone off the server. A number on its own is minutes, 0 is forever. Works on the SteamId of someone who left. | Admin |
| <code>/bring &lt;player&gt;</code> | Bring someone to you. | Moderator |
| <code>/cardsim &lt;packs&gt;</code> | Open a lot of pretend packs and compare what's in them with the odds people are shown. | Superadmin |
| <code>/cleanup &lt;player&#124;left&#124;all&gt; [props]</code> | Remove what a player owns in the world, what people who left own, or everything players own. Add props for only props. | Moderator |
| <code>/cleardecals</code> | Clear bullet holes, blood and bodies for everyone. | Moderator |
| <code>/cloak [player] [on&#124;off]</code> | Make someone invisible. Again to stop. | Moderator |
| <code>/console &lt;command&gt;</code> | Run a console command on the server. With only the name of a setting, shows its value. The engine keeps its own protected commands back. | Superadmin |
| <code>/cuff &lt;player&gt;</code> | Put someone in handcuffs, wherever they are. | Admin |
| <code>/disableearthquake</code><br>also <code>/disableearthquakes</code> | Stop the tremors. | Admin |
| <code>/disablemeteors</code> | Stop the meteors. | Admin |
| <code>/disablestorm</code> | Stop the storm. | Admin |
| <code>/enableearthquake</code><br>also <code>/enableearthquakes</code> | Tremors shake the city now and then. | Admin |
| <code>/enablemeteors</code> | Rocks fall from the sky near people who are outside. They hurt. | Admin |
| <code>/enablestorm</code> | Start an electrical storm. Lightning hurts. | Admin |
| <code>/extinguish &lt;player&gt;</code><br>also <code>/unignite</code> | Put someone's fire out. | Moderator |
| <code>/forcecancelvote</code> | Stop the vote that's running. | Admin |
| <code>/forcelock</code> | Lock the door or vehicle you're looking at | Admin |
| <code>/forceown &lt;player&gt;</code> | Give the property or vehicle you're looking at to someone, or a key if it's taken | Admin |
| <code>/forceremoveowner &lt;player&gt;</code> | Take someone's key to what you're looking at | Admin |
| <code>/forcerpname &lt;player&gt; &lt;new name&gt;</code><br>also <code>/forcename</code> | Change someone's roleplay name. | Admin |
| <code>/forceunlock</code> | Unlock the door or vehicle you're looking at | Admin |
| <code>/forceunown</code> | Take the property or vehicle you're looking at away from its owner | Admin |
| <code>/forceunownall &lt;player&gt;</code> | Take every door, vehicle and key away from someone | Admin |
| <code>/freerpname &lt;name&gt;</code><br>also <code>/freename</code> | Let someone else take a name that's already taken. | Superadmin |
| <code>/freeze &lt;player&gt; [time]</code> | Hold someone in place. Again to let go. | Moderator |
| <code>/gag &lt;player&gt; [time]</code> | Stop someone using voice. Again to allow it. | Moderator |
| <code>/giveammo &lt;player&gt; [amount]</code> | Give ammo for the gun someone is holding, or for all their guns. | Admin |
| <code>/givecardpack &lt;player&gt; &lt;set&gt; &lt;count&gt;</code> | Give a player unopened card packs. | Admin |
| <code>/giveflair &lt;player&gt; &lt;flair&gt;</code> | Give a player a flair: a small sign by their name. They keep it. | Superadmin |
| <code>/giveweapon &lt;player&gt; &lt;weapon&gt;</code><br>also <code>/givewep</code> | Give someone a weapon. | Admin |
| <code>/glimpseclear &lt;player&gt;</code> | Remove everything a player has posted on Glimpse. For someone who isn't here, use their SteamId or the name on their posts. | Admin |
| <code>/god [player] [on&#124;off]</code> | Make someone unhurtable. Again to stop. | Admin |
| <code>/goto &lt;player&gt;</code> | Go to someone. | Moderator |
| <code>/hp [player] &lt;amount&gt;</code><br>also <code>/health</code> | Set someone's health. 0 kills. Leave the name out for yourself. | Admin |
| <code>/ignite &lt;player&gt; [time]</code> | Set someone on fire. Again to put it out. | Moderator |
| <code>/jailtp &lt;player&gt; [time] [small&#124;normal&#124;big]</code> | Put someone in an admin jail where you're looking. Again to let them out. | Moderator |
| <code>/kick &lt;player&gt; [reason]</code> | Remove someone from the server. | Moderator |
| <code>/langdump &lt;language code&gt;</code> | Write every sentence without a translation to the lang folder. Open the menus you want in it first, then run it again. | Superadmin |
| <code>/langreload</code> | Read the files in the lang folder again. | Superadmin |
| <code>/lookup &lt;player or SteamId&gt;</code><br>also <code>/whois</code> | Name, rank, job, money and playtime of anyone who has played here. | Moderator |
| <code>/map [map&#124;default&#124;cancel] [seconds]</code> | Change the map, with a warning for everyone first. On its own it lists the maps this server knows. Use cancel to stop it. | Superadmin |
| <code>/message &lt;player&gt; &lt;text&gt;</code><br>also <code>/notify</code> | Send someone a small notification. | Moderator |
| <code>/mute &lt;player&gt; [time]</code> | Stop someone using chat. Again to allow it. | Moderator |
| <code>/ragdoll &lt;player&gt; [time] [normal&#124;kick&#124;hang]</code> | Knock someone over. Again to let them up. | Moderator |
| <code>/removebillboards [player]</code> | Remove someone's billboards, or everyone's. | Admin |
| <code>/removeletters [player]</code> | Remove someone's letters, or everyone's. | Admin |
| <code>/removespawn &lt;job&gt;</code> | Remove all of a job's spawn points, so it uses the map's. | Admin |
| <code>/resetallmoney confirm</code> | Put everyone back to the starting money, people who aren't here too. Needs confirm after it. | Superadmin |
| <code>/resetconfig &lt;setting&#124;all&gt;</code> | Put a server setting back to normal, or all of them. | Superadmin |
| <code>/resetjailpos</code> | Go back to the map's own jail cells. | Admin |
| <code>/restart [seconds] &#124; full [seconds] &#124; cancel</code> | Restart the server with everybody in it, on the same map. It comes back with the newest version from the Workshop. Use full to stop the whole program, for an update of s&amp;box. | Superadmin |
| <code>/restrict &lt;id&gt; &lt;moderator&#124;admin&#124;superadmin&gt;</code> | Keep a weapon, shop item or job for a rank and up. | Admin |
| <code>/return [player]</code> | Undo the last goto, bring or teleport. | Moderator |
| <code>/set &lt;setting&gt; [value]</code><br>also <code>/config</code> | Change a server setting, or see its value. It's saved. | Superadmin |
| <code>/setjob &lt;player&gt; &lt;job&gt;</code> | Give someone a job, whatever the limits and votes say. | Admin |
| <code>/setlicense &lt;player&gt;</code> | Give someone a gun licence. | Admin |
| <code>/setmoney &lt;player&gt; &lt;amount&gt;</code> | Set how much money a player has. | Admin |
| <code>/setmotd [text]</code> | Change the message of the day. \n starts a new line; nothing at all removes it. | Admin |
| <code>/setmotdtitle &lt;text&gt;</code> | Change the title above the message of the day. | Admin |
| <code>/setrank &lt;player or SteamId&gt; &lt;rank&gt;</code> | Give someone a rank, by its id or name. Works on the SteamId of someone who left. You can't go above your own. | Admin |
| <code>/setskill &lt;player&gt; &lt;skill&gt; &lt;level&gt;</code> | Set which level of a skill a player has. 0 takes it away. Costs nothing. | Superadmin |
| <code>/setspawn &lt;job&gt;</code> | Make a job spawn where you're standing, and nowhere else. | Admin |
| <code>/slap &lt;player&gt; [damage] [times]</code> | Throw someone about, with damage if you want it. | Moderator |
| <code>/slay &lt;player&gt; [normal&#124;explode&#124;rocket]</code> | Kill someone: plainly, with an explosion, or by rocket. | Moderator |
| <code>/spectate [player]</code><br>also <code>/spec</code> | Watch a player, or fly a free camera. Again with no name to stop. | Moderator |
| <code>/stopsounds</code><br>also <code>/stopsound</code> | Stop every sound that's playing, for everyone. | Moderator |
| <code>/strip &lt;player&gt; [weapon]</code> | Take someone's weapons, or one of them. | Moderator |
| <code>/takeflair &lt;player&gt; &lt;flair&gt;</code> | Take back a flair a player was given. One they earned stays. | Superadmin |
| <code>/teamban &lt;player&gt; &lt;job&gt; [seconds]</code> | Keep someone out of a job. No time means until the server restarts. | Admin |
| <code>/teamunban &lt;player&gt; &lt;job&gt;</code> | Let someone hold a job again. | Admin |
| <code>/togglegroupownable &lt;group&gt;</code> | Give the property or vehicle you're looking at to a group of jobs, or take it back | Admin |
| <code>/toggleownable</code> | Choose whether the property or vehicle you're looking at can be bought | Admin |
| <code>/tp [player]</code><br>also <code>/teleport</code> | Move yourself or someone else to where you're looking. | Moderator |
| <code>/tppos &lt;player&gt; &lt;x&gt; &lt;y&gt; &lt;z&gt;</code> | Move someone to a position on the map. | Moderator |
| <code>/unarrest &lt;player&gt;</code> | Let someone out of jail. | Admin |
| <code>/unban &lt;SteamId or name&gt;</code> | Lift a ban, by SteamId or by the banned name. | Admin |
| <code>/uncloak [player]</code> | Make someone visible again. | Moderator |
| <code>/uncuff &lt;player&gt;</code> | Take someone's handcuffs off. | Admin |
| <code>/unfreeze &lt;player&gt;</code> | Let someone move again. | Moderator |
| <code>/ungag &lt;player&gt;</code> | Let someone use voice again. | Moderator |
| <code>/ungod [player]</code> | Make someone hurtable again. | Admin |
| <code>/unjail &lt;player&gt;</code><br>also <code>/unjailtp</code> | Let someone out of the admin jail. | Moderator |
| <code>/unmute &lt;player&gt;</code> | Let someone use chat again. | Moderator |
| <code>/unragdoll &lt;player&gt;</code> | Let someone back on their feet. | Moderator |
| <code>/unrestrict &lt;id&gt;</code> | Let everyone use a weapon, shop item or job again. | Admin |
| <code>/unsetlicense &lt;player&gt;</code> | Take someone's gun licence away. | Admin |
| <code>/weather &lt;sunny&#124;rain&#124;storm&#124;snow&#124;auto&gt;</code> | Change the weather. Auto lets it change by itself. | Admin |

### Bank heist commands

| Command | What it does | Rank |
|---|---|---|
| <code>/heistpot &lt;amount&gt;</code> | Put an amount of money in the bank's vault. | Superadmin |
| <code>/heistready</code> | Let the bank be robbed again right away. | Superadmin |

### Black market commands

| Command | What it does | Rank |
|---|---|---|
| <code>/bmspot [name of the place]</code> | Let goods for the black market be dropped where you're looking. The Drop place tool does more. | Superadmin |
| <code>/bmspotremove</code> | Take away the drop place nearest to you. | Superadmin |

### Casino commands

| Command | What it does | Rank |
|---|---|---|
| <code>/casino</code> | What the casino has taken in and paid out. | Superadmin |
| <code>/casinoreset</code> | End the game at the casino table or machine near you. Bets that have no result yet go back. | Admin |

### Darts commands

| Command | What it does | Rank |
|---|---|---|
| <code>/dartsreset</code> | Call off the darts match at the board near you. Everybody gets their stake back. | Admin |

### Fishing commands

| Command | What it does | Rank |
|---|---|---|
| <code>/fishmarket</code> | Put a stall that buys fish where you're looking. | Superadmin |
| <code>/fishremove</code> | Take away the fish market or the marked water you're looking at. | Superadmin |
| <code>/fishwater [length] [width]</code> | Say that what you're looking at is water, so people can fish there. The size is in inches, the first one away from you. | Superadmin |

### Karts commands

| Command | What it does | Rank |
|---|---|---|
| <code>/kartdoor</code> | Put the entrance to the karts where you're looking: against a wall or on the ground. | Superadmin |
| <code>/kartrebuild</code> | Put the kart hall up again, for everybody. | Superadmin |
| <code>/kartstart</code> | Start the next kart race right away, with whoever signed up. | Superadmin |
| <code>/kartstop</code> | Stop the kart race. Everybody gets their money back. | Superadmin |

### Mining commands

| Command | What it does | Rank |
|---|---|---|
| <code>/minedepot</code> | Place an ore exchange and refinery. | Superadmin |
| <code>/mineremove</code> | Remove a vein or ore exchange. | Superadmin |
| <code>/minevein</code> | Place a replenishing mineral vein. | Superadmin |

### Pool commands

| Command | What it does | Rank |
|---|---|---|
| <code>/pool</code> | How the pool tables stand, and how much money is on them. | Superadmin |

### Server commands

| Command | What it does | Rank |
|---|---|---|
| <code>/testvehicle [clear]</code> | Make a plain car to try vehicles with, or remove yours | Superadmin |

### Vaults commands

| Command | What it does | Rank |
|---|---|---|
| <code>/vaultremove</code> | Take away the vault door you're looking at. The owner gets back what it cost the fitter. | Superadmin |

### Weed commands

| Command | What it does | Rank |
|---|---|---|
| <code>/weedspot [name of the place]</code> | Let the buyer stand where you're looking, some of the time. He'll face you. The Weed buyer tool does more. | Superadmin |
| <code>/weedspotremove</code> | Take away the buyer's place nearest to you. | Superadmin |
