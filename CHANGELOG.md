# Changelog
All notable changes to the ParadiseUO client are recorded here.

---
## 01/02/27
* ***Fix:*** Other players, followers, and escorts never block the way. They used to below full stamina
* ***Change:*** Hotkeys on the menu bar is between Help and Options, in green with the rest of the client's own buttons
* ***Change:*** Bulletin boards list each message by its title and then its author, without the date, which used to be cut off

## 01/01/27
* ***New:*** The menu bar has Help again, left of Options. It opens the game's help menu, for reaching staff or getting unstuck
* ***New:*** The menu bar has Hotkeys, a window with every key that does something, in groups: movement, combat, chat, each action bar's cells, macros, scripts, and the rest. A key that two things share is pointed out, with both names. It was a tab in the options
* ***New:*** War mode, opening the chat line, and the previous and next message can be put on other keys, or turned off. They start on Tab, Enter, Ctrl Q, and Ctrl W
* ***Fix:*** Typing [ for a command, or another character that starts a kind of speech, opens the chat line on any keyboard, even where it takes AltGr
* ***Change:*** Target Self starts on the key under Escape on any keyboard, for new accounts
* ***Change:*** The game's own messages are in normal English, such as "You are too encumbered to move." Old English is left to the people who talk
* ***Fix:*** A creature that starts chasing moves at its own pace from the first step, instead of darting one tile and stopping. One that falls behind, as in a moment of lag, catches up over several steps
* ***Fix:*** A creature that changes direction often no longer jumps ahead as soon in a moment of lag
* ***Fix:*** A creature that attacks or casts as it reaches its target is seen doing it. Its swing used to be lost while its last step was still being drawn
* ***Change:*** The legs of creatures and other players move with their speed, so fast ones no longer skate and slow ones no longer run in place
* ***Fix:*** A creature that stops, or walks a tile at a time, no longer holds its legs in mid-step before it stands
* ***Fix:*** Making the Hotkeys window bigger gives its list the room: a wider one makes only the names wider, and a taller one shows more keys. It keeps its size, and a long name is no longer cut off

## 12/31/26
* ***Fix:*** The game is always in English. On a computer set to French, German, or another language that Ultima Online comes in, most of its text used to follow
* ***Fix:*** The status window has no stray lines beside mana's icon and maximum stats' either
* ***Fix:*** When the server asks several questions in a row, as for a town crier's message, answering one with Enter no longer cancels the next
* ***Change:*** The Scripts, Macros, and Agents windows say what they are for in their title bars, and the Options window says it is a work in progress
* ***Change:*** The Looter always opens at its smallest height, for every character, and its Set Loot Bag button is now Set Bag
* ***Change:*** The Scripts window always sorts scripts into the default skill groups, whatever groups a player has made in the skills window
* ***Change:*** Groups a player makes in the skills window go on top of the list instead of the bottom
* ***Removed:*** The world map's Options menu, with map sizes, the web map, zones, and the rest of it. Follow player, Tilt map, and Handle position moved to the main menu
* ***Change:*** The names over each group of tabs in the options are dimmer than the tabs, and the first tab under each has the top line it was missing
* ***Fix:*** Logging out near someone whose size the server sets no longer crashes the client
* ***New:*** The movement keys can be changed, on the options' Hotkeys tab. Each direction has two, so WASD and the arrow keys both work at once, and the option to choose between them is gone
* ***Fix:*** The movement keys start out in the same place on any keyboard, such as ZQSD on AZERTY
* ***New:*** Set script, on the action bar's menu, lists the shared scripts in the same groups as the Scripts window. Pressing the cell starts the script, and pressing it again stops it
* ***New:*** A shared script's menu in the Scripts window has Put on Action Bar and Set Hotkey
* ***Change:*** The shared scripts load at login and are kept for next time, so they start at once and work when GitHub can't be reached

## 12/30/26
* ***Change:*** Of two opposite movement keys held together, such as A and D, the one pressed last wins, and letting go of it goes back to the other. W and A used to win every time
* ***Change:*** The movement keys cancel a walk set on the map or with a click, as the mouse already did
* ***Change:*** The route on the world map is a thin, faint dashed line, like the guard zones' outline, and the green line to its end is gone
* ***Fix:*** Walking into an open door closes it out of the way, instead of shaking the character in place. Each door is used once and gets a moment to answer, and running diagonally past one slides along beside it
* ***Fix:*** The ping on the menu bar and in the network window comes back after the server goes quiet, instead of a dash until the next login
* ***Fix:*** A few pieces built into the map no longer hide the server's own, or sink into their floor
* ***Fix:*** The words on the paperdoll's buttons are sharp. The buttons were drawn a pixel smaller than their art, which blurred every letter
* ***Change:*** The action bar lists scripts under Set script, apart from macros
* ***New:*** The Scripts window is wide, and says what each shared script does and how to use it beside its name. Search looks through what they do as well as their names

## 12/29/26
* ***Change:*** The brazier built into the map on Terathan Keep Underground's pavilion is hidden
* ***Change:*** A light color that the server sets on an item wins over the one its art gives, so a crystal that glows green can glow red
* ***New:*** Musicianship has a button in the skills window, for the server's new check of how a bard's songs would do against a creature
* ***Change:*** The Bandage agent waits as long as a bandage takes on the shard, from Dexterity, in place of a delay or formula set by hand, and only bandages someone poisoned once the healer can cure
* ***Removed:*** Chivalry, Faster Casting, Faster Cast Recovery, and the waits worked out from them in the Self Heal agent, which uses the shard's own casting times
* ***Removed:*** Cooldown bars set off by messages, and their editor in the options. The buff bar shows how long effects last. A script can still make a bar of its own
* ***Change:*** The shared scripts' skill categories are inside one category, Skill Training, which starts closed, so the list is only that and Utility until it's opened
* ***Change:*** The options have small tabs in place of nine long pages, in groups: Playing, Windows, Screen, Sound and Chat, and Other. Hotkeys, filters, friends, graphic replacements, and the item database have tabs there, and most labels are plainer
* ***Change:*** Settings that few would change are gone from the options, and everyone has the same value for them. Some of those values are new: items in original containers scale with the window, opened corpses don't open again, health bars are saved at logout, nameplates avoid each other, enemies aren't grayed, party members have their own aura color, and doors aren't closed behind the player
* ***Change:*** The menu bar has Looter, Scripts, Macros, and Agents. Tools, Info, and the Assistant are gone, and what else they had is in the options: Wiki, Help, and Object Lookup under Help, New Action Bar under Other Windows, and the switches for nameplates and the buff bar on their own tabs
* ***Change:*** The menu bar's labels are gold for the character, light blue for the map and tools, and green for the client, and white under the mouse. Quests comes before Journal
* ***Fix:*** The menu bar's labels are centered by their letters, and no longer a pixel or two to the left
* ***Change:*** The Looter starts at its smallest height, and the progress bar for skill gains is off, for new characters
* ***New:*** Agents is its own window, with auto loot, scavenging, dressing, buying, selling, bandaging, healing, organizing, and stat locks
* ***Change:*** Screen effects are three switches, without the rules and looks behind them
* ***Fix:*** The options' tabs are in one column that scrolls up and down, instead of three that scroll sideways
* ***Fix:*** The status window has no stray line beside Dexterity's icon

## 12/28/26
* ***Change:*** A shared script that isn't named after a skill is listed in the category that shares its folder's name, so Kindling is with the gathering skills
* ***Change:*** Resizing a grid container snaps to whole columns and rows, so nothing is left over around the cells. The window is wider by the scroll bar while there is one, and keeps its columns and rows when the scale or border changes
* ***New:*** A grid container's options can show its name while it's open, with Show Name, off by default, and move the resize handle to another corner of every container, with Handle Position
* ***Change:*** The grid container's resize handle is the larger gem that the world map has
* ***Change:*** A buff's bar has its name at the left end and its seconds at the right, both centered in the bar's height. The seconds have an outline like the name, and a name too long for the space is shortened
* ***Fix:*** Speech, names, and health over a character sit just above the head, and no longer far above it after a weapon is raised. Things in hand aren't counted, and hats and mounts are
* ***Fix:*** A backpack that's minimized at logout opens at its full height again next time
* ***Change:*** The target's health bar first opens under the menu bar, to the right of the player's own, instead of in the corner behind the menu bar
* ***New:*** A new character starts with its own health bar open, under the menu bar on the left
* ***Change:*** The world map opens in the top right corner, at any size, until it's moved. Everyone's does once, wherever it was before
* ***Change:*** The world map's resize handle is in the bottom left corner by default, for everyone once. Its option is called Handle position, and the grid container's is Handle Position
* ***Change:*** Health bars, nameplates, and the window title's stats list hit points, stamina, and mana in that order, as the status window does. Mana used to come before stamina
* ***New:*** An account starts with a fifth macro, Toggle Options on Escape. It does nothing when the same press cancels something, such as a target cursor
* ***Fix:*** Accounts made before Target Self and Attack Closest Target traded keys get the new ones at their next login, unless the player changed either. They get Toggle Options too, unless Escape is taken
* ***Change:*** Hide macro target message is on by default for new characters, so a macro that picks a target no longer shows "Target: name" overhead
* ***Change:*** Return to default zoom after unpressing Ctrl is on by default
* ***Change:*** The starting towns' descriptions, at character creation, are the shard's own instead of the ones in the UO files, whose shops and lore didn't match
* ***Change:*** Those descriptions are only a few lines and the town's guild halls, so all of it shows at once, and the scroll bar is gone
* ***Change:*** The map there is the shard's own, drawn as an old map on parchment. The UO files' pictures are gray and white, and Trammel's joins other land to the Isle of the Avatar
* ***Change:*** The towns' names there are larger, in dark ink, and white for the one that's selected or under the mouse. Each was placed by hand, clear of the coasts, and Britain is selected at first
* ***Change:*** The gems that mark the towns there are the shard's own, since the UO files' have stray pixels around them
* ***Change:*** Speech in a color too dark to read, such as many shopkeepers have, shows in a lighter shade of it, overhead and in the journal. The player's own speech keeps its color
* ***Change:*** A new character's action bar starts with only the dagger and bread, on 1 and 2
* ***Fix:*** Opening any container no longer crashes the client. Its options menu was built before its contents were ready
* ***Change:*** Logging out or quitting goes back to the account's character list, by logging in again, instead of to the login screen. That screen only appears when a login fails or the connection is lost, or when the client is started without the launcher
* ***Removed:*** The character list's Modern View, and its two arrows. Double-clicking a character or pressing Enter logs in
* ***Fix:*** Leaving war mode, or opening the status bar, somewhere without music no longer plays the last place's track
* ***Fix:*** The death tune plays even when Combat music is off, and the place's track comes back when it ends
* ***Change:*** While the Loot Helper is open, no corpse opens its own window, whether auto loot, auto open, or a double-click opened it. Before, only the ones the Loot Helper asked for stayed closed. Its Hide containers option is gone
* ***Change:*** The Loot Helper opens and lists every corpse within two tiles by itself, human ones included, whatever Automatically open corpses and its options say. Its Open human corpses option is gone, with the button that held it
* ***Fix:*** The Loot Helper no longer opens empty corpses again and again, which filled the action queue and kept it, and auto loot, from getting to new ones
* ***Fix:*** The Loot Helper lists a human corpse's gold and other loot, not only what it was wearing
* ***Fix:*** The world map's guard zone lines are fainter, and don't shimmer as the map moves. They're drawn from whole pixel to whole pixel
* ***New:*** The server can show effects on anyone, not only the player. A gem appears in the corner of the health bar of anyone who has some, and clicking it opens a shelf of their icons above the bar, with the time left on each
* ***Fix:*** The server no longer drops a player who takes more than two or three minutes at character creation. The keep-alive ping turned into an ICMP ping after the first one, which the server doesn't count
* ***Fix:*** A player who runs out of stamina walks until it's back to 10, as the server has it, instead of starting to run again at 2
* ***Fix:*** Finishing a character after the connection was lost says so, instead of waiting on "Creating character..." forever
* ***Removed:*** Macros from the settings copied over from older versions, since they brought back the six that every character used to start with. The old files stay where they were
* ***Change:*** The nine pieces of armor built into Strength and Steel, in Britain, are hidden, so the shard can fill its case and walls with something else
* ***Fix:*** The menu bar's buttons sit in the middle of it, a pixel lower, in line with its arrow. Tools and Info come after the FPS and ping
* ***Change:*** The standard status window spaces its icons and numbers evenly, and its columns are a little wider. Hit points, stamina, and mana are on one line, as `71/71`, and weight is a percent, with the stones in its tooltip
* ***New:*** Holding Shift walks with the movement keys, whether or not they're set to run
* ***New:*** An account starts with four macros: Attack Closest Target on the spacebar, Target Self on the tilde key, Toggle Inventory on B, and Toggle Paperdoll on C
* ***Change:*** Selecting the nearest or next hostile target skips the player's own followers, and a macro stops when its Select action finds nothing, instead of going on with the last target
* ***Change:*** Action bars show items at their own size, or smaller if they don't fit, instead of stretching them to fill the cell
* ***Change:*** An action bar's count is white, in the bottom left corner, like a stack's in a backpack. Its hotkeys are shown by default. One too wide for its cell is shortened, as `CSF1` for Ctrl + Shift + F1 or `12K+`, never resized, since the UO font only looks right at its own size
* ***Change:*** The grid container's top bar holds only its options button. The bag button's choices are in the options, and a container's name only shows while it's minimized
* ***Change:*** Every grid container is kept sorted until Keep Sorted is turned off in its options, ones opened before included
* ***Change:*** The grid container has a scroll bar only when its items don't fit. Empty slots fill the window and no more
* ***Removed:*** The grid container's search bar, with its option, and its sort button
* ***Change:*** A new character's action bar is named "Action Bar - Right click to configure," and Hide label in its menu is Hide action bar name

## 12/27/26
* ***Change:*** The world map's resize handle is a larger gem, and Resize handle, in the Options part of its right-click menu, moves it to any corner
* ***Fix:*** The FPS and ping windows stay closed after a restart when they're turned off from the top bar
* ***New:*** The client can leave out pieces built into the map files that the server can't remove, listed in `HiddenMapPieces.cs`. The first is a moongate in Terathan Keep Underground
* ***Fix:*** The party can't loot a member's corpse until that member allows it, as the party window has always said. The server was never told, so it let everyone loot. `/loot` now changes the setting too, instead of only the window's text
* ***Fix:*** The login screen's version numbers sit in the middle of their bar
* ***Removed:*** The macros a new account started with, such as Alt+P for the paperdoll. The menu bar opens the same windows, and a new account starts with no macros
* ***New:*** The world map outlines guard zones with a dashed white line. Show guard zones, in the Show part of its right-click menu, turns it off
* ***Change:*** Everything a player can change is in one `Settings` folder beside the launcher: `Shared` for what every account uses, `Scripts`, and a folder for each account with one for each of its characters. Options, macros, hotkeys, sound, and filters follow the account, and window positions, dress, looting, and shopping follow the character. Old settings are copied over once, and the old files stay where they were
* ***Removed:*** The window that asked which copy of a settings file to keep. Each client writes only what was changed in it, and a setting changed in two clients takes the newest value
* ***Removed:*** Settings transfers, in the Advanced options. A new character starts with its account's options, and the launcher copies settings from one account to another
* ***Change:*** An account opened from the launcher can't have its username changed on the login screen, and `-hide_username` shows only its first letters there
* ***Change:*** Turning no longer pauses movement. A second movement key turns and starts running at once, and changing direction while moving is instant. A lone key from a standstill turns at once, then waits up to 50 milliseconds for a second key before the first step. With the mouse, a turn from a standstill still pauses
* ***Removed:*** The starting point, stat, and skill screens of character creation. It goes from appearance straight to the starting town, since the server starts every character the same way
* ***New:*** The view fades to a new brightness over 1.5 seconds, such as on entering a dungeon or casting Night Sight. Lightning flashes and the first light after login still apply at once
* ***Change:*** The login screen's version numbers are back at the bottom, on a see-through dark bar as wide as the screen
* ***New:*** The Scripts window lists the shard's shared scripts under the player's own, in the same categories as the skills window, folded until opened. The separate library window is gone
* ***Change:*** The Python files are called scripts, and macros are only the lists of actions that a key or button sets off. The scripts are copied to `Settings/Scripts`, and the commands are `playscript`, `stopscript`, and `togglescript`, with the old names still working
* ***New:*** A new character's action bar holds their guide book, bread, lantern, and dagger. It has six cells, on the number keys 1 to 6, and its label says so
* ***Fix:*** Action bars count and use what's in the backpack from the moment of login, without the backpack being opened first
* ***New:*** The menu bar shows the frame rate, such as 143hz, and the ping, such as 64ms, on two buttons between Info and Options. Clicking one opens its full window, and both are gone from the Info menu
* ***Fix:*** The gold frame of the menu bar's buttons looks the same at any width. It used to be squeezed on short ones, such as Quit
* ***New:*** Keep at bottom center, in the action bar's menu, holds the bar above the chat line at any window size. It's on for new bars, and dragging the bar away turns it off. Several such bars stack
* ***Fix:*** Windows pushed inward by a smaller game window go back to their own spots once it's large again, and those spots are what gets saved. Windows attached to each other move as one instead of scattering
* ***New:*** Macros have a window of their own under Tools, in place of the Assistant's Macros tab
* ***Removed:*** Commands and Patch Notes in the menu bar's Info menu
* ***Fix:*** The light of a glowing creature, such as a fire elemental, is centered on its body whichever way it faces, and no longer goes out beside a wall
* ***New:*** The hue of a glowing creature's light item picks its color, by its number in `LightColors.cs`. 33 is a new medium orange
* ***Change:*** The menu bar's labels are light on a plain dark backing instead of black on marble, and all sit at the same height. The bar itself is darker to match
* ***Change:*** On an action bar cell, Set spell groups the spells by circle, Set skill lists only the skills the character has any of, with the rest under Others, and the bar's own settings are under Bar Options
* ***Change:*** The login screen has no Options, Credits, or Quit buttons, and its two version numbers are in the top corners
* ***Change:*** Right-clicking anywhere on an action bar, its label included, opens a menu with Rename bar, Hide label, Size, Show hotkeys, and Delete bar. On a cell, the same entries are under Bar Options
* ***Change:*** The action bar's menu has no Options submenu, and is rebuilt on every right-click. Set spell goes straight to the Magery spells, and both kinds of macros are under one Set macro
* ***Removed:*** Other spell schools, weapon abilities, Quick set spell, Use object, Set Rows, Set Columns, and the item counter settings, from the action bar's menu
* ***New:*** A window dragged past the edge of the game window snaps back so that all of it shows, on its own or with the windows attached to it. Every window does so a second after login, and after the game window changes size, and the menu bar does at any time. Restore Windows is gone, since nothing is left to restore
* ***Fix:*** Changed wording reaches clients that are already installed. The English text now comes from the client itself, and `Data/language.EN.ini` is a copy of it for translators. It used to be written once and only gain new entries
* ***Change:*** Automation is named Assistant, in the Tools menu and in the window's title
* ***Fix:*** Options sections stay in one column instead of running off the right side, and the window is at least 640 wide. Health Bars and Names is now Bars and Names, and all of the page buttons are the same width
* ***Change:*** Peace/War is at the top of the paperdoll's buttons
* ***Change:*** Opening the world map only prints "World map loaded!"
* ***Change:*** Saved passwords are encrypted with AES, using a random key kept in the player's user folder instead of the computer's name. Passwords saved before are still read, and re-encrypted. Logins no longer appear in the logs
* ***New:*** `-launcher_account`, sent by the launcher, leaves saving the login to the launcher and hides Save Account and Autologin on the login screen
* ***Change:*** Player guilds are called clans in everything the client shows, including the clanstone, the clan deed, their menus and messages, and clan chat. `ClanWording.cs` rewords the UO files' own text as it loads
* ***New:*** Clan, a button on a player's own paperdoll, opens the window about their clan
* ***Change:*** The container window's menus are sorted out. One button sorts, and what it sorts by is in the options menu, with Keep Sorted beside it. Highlights and bands have their own submenu, the bag icon holds everything about selecting and looting items, and options that repeated another one or only affected the original view are gone
* ***Fix:*** Labels over an item in a bag or on the modern paperdoll no longer overlap when one wraps onto a second line
* ***Fix:*** A full-size game view always covers the whole window. It could sit 10 pixels in from the corner, most often on a new character's first login
* ***Fix:*** The letters on the paperdoll's buttons keep even strokes at any scale
* ***Change:*** An action bar's name is white
* ***Change:*** A new character starts with only an action bar open, in the top left corner, also when it has the same name as an earlier one. The world map opens in the top right corner the first time
* ***Change:*** The paperdoll's buttons use the art in the player's UO files. Guild, Peace, and War are the original buttons, and the rest are lettered onto a blank one made from the originals
* ***Change:*** In the menu bar, clicking a button whose window is open closes it. Dragging any part of the bar moves it, its buttons sit farther apart, and Log Out is now Quit
* ***Change:*** Fitting the whole map in the window happens only in fullscreen. In a window, the world map's lowest zoom is level 0, an eighth of a pixel to a tile, and Britannia always wraps
* ***New:*** Dragging with the left button pans the world map in fullscreen, as the right button does
* ***Fix:*** The skills window opens tall enough for every group. Its contents were laid out for its old height
* ***Change:*** The skills window has New Group and Reset Groups across from each other at the top, and Show Real and Show Caps side by side at the bottom
* ***Fix:*** The question asked before quitting fits inside its frame, and says "Quit Paradise?"
* ***Change:*** Options has nine pages: General, Controls, Combat, Bars and Names, Windows, Containers, Chat, Display, and Advanced. Each is one column that scrolls, and the window opens at the same size on all of them
* ***Removed:*** Settings the shard has no use for: guild and alliance chat, item counters, the old skills window and buff bar, large container windows, separate scales for single windows, and technical settings such as mouse threading. `HiddenOptions.cs` keeps them, and their saved values no longer apply
* ***Change:*** The world map zooms in six steps: the overview, then levels 1, 2, 4, 5, and 6
* ***Change:*** The buttons on a player's own paperdoll are Story, Titles, Fame, Karma, Guild, Party, and Peace/War, with new art. The scrolls are gone from it, and stay on everyone else's
* ***Change:*** A story can hold 10,000 letters. It saves while it's written, and its window grows by up to five lines to fit
* ***Change:*** The menu bar is Paperdoll, Status, Inventory, Skills, Journal, Quests, Map, Tools, Info, Options, and Quit, with each button only as wide as its label
* ***Change:*** Tools holds Macros, Assistant, Loot Helper, New Action Bar, and Object Lookup. Info holds Commands, Wiki, Patch Notes, Help, Nameplates, Buffs, FPS, and Ping
* ***Change:*** The skills window opens just tall enough to show every group without a scroll bar
* ***Change:*** The world map's corner handle is back. It resizes the window, always 16:9, and never below 320 by 180
* ***Change:*** Panning the world map in fullscreen no longer snaps back to the player. It does once the map is windowed again, if Follow player is on
* ***Change:*** Follow player is in the world map's Options, above Tilt map, and the menu's first level has no gaps. The coordinates no longer show the zoom level
* ***Change:*** The world map window is 16:9, in 320 by 180, 480 by 270, 640 by 360, or 960 by 540
* ***Change:*** The world map has 4 zoom steps: an overview, a region view at 2 tiles to a pixel, a town view at 1, and a close-up at 4 pixels to a tile. It starts in the town view
* ***Change:*** Tilt map is in the world map's Options again, and Go to location is gone. Clear destination shows in its place while a destination from a treasure map, the markers manager, or the web map is set
* ***Fix:*** Pressing two movement keys a moment apart moves diagonally right away, instead of turning the first key's way and losing a turn delay. A single key from a standstill waits 50 milliseconds for a second one, and letting go of two keys a moment apart no longer turns the player at the end. Quick taps still turn or step
* ***Change:*** The world map window no longer locks or resizes by its corner. Left-dragging always moves it, and Map size, under Options in its right-click menu, sets it to small (250), medium (400), large (600), or extra large (800). A saved size goes to the closest one. Double-clicking toggles fullscreen
* ***New:*** Dragging with the right mouse button pans the world map. It snaps back on release while Follow player is on, and stays put while it's off. This replaces panning with the left button, the middle button, or Alt
* ***Change:*** The world map's right-click menu is sorted again. Follow player and Tilt map come first, then what can be done at the clicked spot, then the submenus Maps, Markers, Show, and Options, then Close map. Show holds everything drawn besides markers, and One map at a time is under Maps. Nothing is more than two menus deep
* ***New:*** The world map shows one map at a time: Britannia, the Lost Lands, or a dungeon with its floors side by side, with black around it. Britannia repeats past its edges. Maps, in the right-click menu, lists every map, and picking one turns Follow player off until Current map is picked. One map at a time, in Options, turns this off and brings back the full map
* ***New:*** The maps are laid out in `Pages.txt`, in the markers repository, so changing a layout only needs a Markers-Deploy
* ***Change:*** The world map has 3 zoom steps instead of 11: an overview that fits the whole map in the window, a region view, and a close-up. The overview is skipped when the region view already fits. Every marker group shows at every step on a dungeon's map
* ***Change:*** Follow player and Tilt map are at the top of the world map's right-click menu. Pathfind shows only when the spot that was clicked is on the map the player is in
* ***Change:*** The Loot Helper has no title. Its options button sits beside Loot All and Set Loot Bag
* ***Fix:*** The page buttons in Options are all as wide as their column
* ***Change:*** New Group in the skills window is text like Reset Groups, and the skill total uses the font of the skill values

## 12/26/26
* ***New:*** Status, a button in the menu bar beside Paperdoll, opens the status window or brings it to the front
* ***Change:*** In the menu bar, Character is now Paperdoll, and World Map is now Map
* ***Change:*** The info bar is off by default for new characters. Show info bar, in the options, turns it on
* ***Change:*** The standard status window holds only what the shard uses: strength, dexterity, intelligence, hit points, stamina, mana, maximum stats, armor, weight, damage, gold, and followers. It has 12 cells instead of 24, cut from the original picture. The button that opens the buff bar is labeled Buffs

## 12/25/26
* ***Change:*** Skills that aren't on the shard (Necromancy, Focus, Chivalry, Bushido, Ninjitsu, Spellweaving, Mysticism, Imbuing, and Throwing) no longer appear in the skills windows, macros, or the counter bar
* ***Change:*** The skill groups are Fighting, Hunting, Magic, Taming, Music, Thievery, Crafting, and Gathering, in that order. Every character's saved groups are replaced with these once
* ***New:*** Pathfind, near the top of the world map's right-click menu, walks to the spot that was clicked, with no coordinates to type. It replaces Pathfind to location
* ***Change:*** The world map's right-click menu is Pathfind, Markers, and Options. Markers holds Toggle markers and Marker options. Follow player, Tilt map, Go to location, Info toggles, Web map, and Save & close are in Options. Labels share one style, and marker groups and zone files are listed by name alone
* ***New:*** Macro Library, a button in the Macros window, lists the shard's own macros and runs them straight from the macros repository, with nothing to download. It has one for training each of 47 skills, and Auto Bandage. It replaces the Public Script Browser, which listed TazUO's scripts
* ***New:*** A small world map opens in the top right corner on a character's first login, at zoom level 4. New characters' maps start at 250 by 250 instead of 400 by 400
* ***Change:*** Scripts are called macros throughout, and the name Legion is gone from everything players see. Macro Scripts is now Macros, and the window behind Automation is named Automation. The commands are `playmacro`, `stopmacro`, and `togglemacro`, and the old names still work
* ***Change:*** Macros are saved in `Data/Macros` instead of `LegionScripts`. An existing folder is moved the first time a character logs in
* ***Change:*** Also close doors is on by default for new installs, and the auto follow distance is `2` tiles instead of `1` for new characters
* ***Fix:*** Auto follow falls in behind the target and rounds corners where it did, instead of walking alongside. It walks to the tile the follow distance behind on the target's own trail, and uses distance alone until there's a trail
* ***Fix:*** Right-click menus open below and to the right of the mouse, instead of starting a little above it

## 12/24/26
* ***Change:*** The menu bar is Character, Inventory, Journal, World Map, Tools, and Info. Loot Helper, Automation (the Assistant), Macro Scripts (Legion Script), Action Bars, and Object Lookup (the old Info) are under Tools. FPS (Debug), Ping (the network stats), Nameplates, and Commands are under Info. More +, with Help, Radar Map, the extra tools, and the developer windows, is hidden
* ***Change:*** Beards on the female paperdoll sit a pixel farther right, centered on the face
* ***New:*** Character creation offers starting points (Fighter, Mage, Tamer, Bard, or Custom) in place of the professions. The skill picker takes three skills instead of four, with numbers that can be typed. Skills that aren't on the shard or that do little for a new character are left out
* ***Change:*** Going back during character creation returns to the previous screen and keeps what was entered
* ***Change:*** Races are gone from character creation, and the starting town screen no longer names the facet
* ***Change:*** Gender in character creation is a list with two nonbinary choices, one for each body, and every character can have facial hair
* ***Fix:*** The pants color picked for a female character is shown and used
* ***Change:*** Snakes and alligators, and creatures that share their art, cast no shadow while they swim

## 12/23/26
* ***Change:*** The world map's Free view is now Follow player, and works the other way around: on keeps the map centered on the player, and off lets it be dragged

## 12/22/26
* ***New:*** Double-click the title on your own paperdoll to open the titles menu
* ***Fix:*** Wrapped text in quest offers and other gumps no longer runs under the scroll bar. The first letter of each wrapped line was measured as a different letter. Text that touches its edge is no longer smeared either

## 12/21/26
* ***Change:*** Free view and Tilt map are at the top of the world map's right-click menu. Reload markers, Import Map File, and the three marker toggles moved up into Markers, and Map Marker Options is renamed Toggle Markers

## 12/19/26
* ***Change:*** "Hide marker" is at the top of the world map's right-click menu. The name and healthbar options and Follow are no longer in submenus of their own, and Font Style and the "None" font are removed
* ***Change:*** The world map uses the Avadonian font by default for new characters
* ***Fix:*** The world map's "Show marker icons" is saved
* ***New:*** Right-click a marker on the world map to hide it. Hidden markers are saved per character, stay hidden when the marker moves, and come back from the Markers menu, nearest to the click or all at once
* ***Change:*** The world map's right-click menu is sorted into Markers, Info, Navigation, Web Map, and Options. Flip map is now Tilt map, and Free view is a single toggle without the list of maps
* ***Change:*** Clicking a menu entry that only opens a submenu no longer closes the menu
* ***Fix:*** Land tile 0x7F, a grass tile whose art is the purple "UNUSED" placeholder, is drawn as normal grass
* ***Fix:*** Map scenery with no art in the client's files is hidden instead of showing a placeholder

## 12/14/26
* ***Change:*** A paperdoll title too long for its scroll is drawn in a smaller font instead of running past it

## 12/12/26
* ***Fix:*** Text in gumps and other wrapped text no longer runs past the edge of its box. Spaces were counted narrower when wrapping lines than when drawing them

## 12/11/26
* ***New:*** Zoomed all the way out, the world map shows only towns, dungeons, connectors, and moongates. Which marker groups show at which zoom comes with the markers
* ***Change:*** "Always show markers at any zoom" is removed, and the client's own markers no longer shrink to dots when zoomed out. Marker names follow "Show marker names" at every zoom
* ***Change:*** The world map's "Show Your Name" and "Show Group Name" are off by default for new characters

## 12/04/26
* ***Change:*** When a launcher update is out, the Play button turns into Update Launcher, then Restart Launcher. With Auto install updates on, the update downloads by itself

## 12/03/26
* ***Change:*** The launcher no longer shows seasonal snow and pumpkins
* ***Change:*** The launcher installs client updates automatically, and existing installs are switched on once
* ***New:*** "Run with movement keys" makes WASD and the arrow keys run, while the mouse still walks near the character. It is on by default
* ***Change:*** WASD movement is on by default for new installs

## 12/02/26
* ***Change:*** TazUO branding, links, polls, and the version history popup are removed
* ***Change:*** "Force tooltips on pre-tooltip servers" is off by default
* ***Change:*** Updates now come from the ParadiseUO repositories only
