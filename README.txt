SNOWTOPIA ECONOMY  (version 1.0)
================================

This mod brings money to Snowtopia: everything you build has a price,
and your resort earns its living from its skiers.

You need: Snowtopia on Steam, on Windows (tested with version 1.1.1).
The mod's in-game text and the installer messages are in French for now.


INSTALL
-------
1. Close Snowtopia.
2. Extract the whole .zip (right-click > Extract All).
3. Double-click INSTALLER.bat. It finds the game by itself.
4. Start the game from Steam. Your balance appears in the top left corner.

Windows may show a warning because the file comes from the Internet.
If you trust where you got it: "More info", then "Run anyway".
Otherwise, install by hand.


INSTALL BY HAND
---------------
1. In Steam: right-click Snowtopia > Manage > Browse local files.
2. Copy everything inside the "fichiers" folder there,
   next to Snowtopia.exe.
   If you already have BepInEx, only copy
   fichiers\BepInEx\plugins\SnowtopiaEconomy into BepInEx\plugins.


HOW TO PLAY
-----------
- New game: 25,000 euros. An existing save gets 25,000 euros,
  plus 25,000 euros per reputation level.
- Click your balance, or press F7, to open the Finances window:
  daily report, ski pass price and loans.
- Prices appear in the tooltips and next to the cursor
  (in red when you can't afford it).

What earns money: ski passes, services (drinks, meals, massages...)
and a bonus when a skier leaves happy.
What costs money: buildings, decorations, research, lift upgrades,
wages and upkeep.
Demolishing refunds 50% of the price, or 100% if construction isn't finished.

If your ski pass is too expensive, fewer skiers come. The "Prix juste"
(fair price) button sets it to match the size of your resort.
Below 0 euros you can't build anymore, but the resort keeps running.


CHANGE THE DIFFICULTY
---------------------
Start the game once, close it, then open this file with Notepad:
BepInEx\config\snowtopia.economy.cfg

ArgentDeDepart          starting money
MultiplicateurCouts     cost multiplier (0.5 = easy, 1.5 = hard)
MultiplicateurRevenus   income multiplier (1.5 = easy, 0.7 = hard)
SalaireHoraire          hourly wage per worker
ToucheFinances          key that opens the Finances window


SAVES
-----
Money is stored in separate files. To be safe, back up your saves before
trying the mod. They are here:
%USERPROFILE%\AppData\LocalLow\Tea For Two\Snowtopia\Saved


UNINSTALL
---------
In the game folder, delete BepInEx\plugins\SnowtopiaEconomy.
If you have no other mod, also delete the BepInEx folder and the files
winhttp.dll, doorstop_config.ini, .doorstop_version and changelog.txt.


SOMETHING IS WRONG?
-------------------
- No balance on screen: check that winhttp.dll is next to Snowtopia.exe
  and that BepInEx\plugins\SnowtopiaEconomy exists.
- Windows refuses to write in the game folder: right-click INSTALLER.bat >
  Run as administrator.
- The game was updated: the mod may need a new version.
- To ask for help, send the file BepInEx\LogOutput.log.


WHAT'S IN THE FOLDER
--------------------
INSTALLER.bat            double-click this
fichiers                 the mod and the BepInEx loader, copied into the game
fichiers_installateur    the script used by INSTALLER.bat
code_source              the mod's code, for the curious
LISEZMOI.txt             this file in French


CREDITS
-------
Unofficial mod, not affiliated with Tea For Two, the studio behind Snowtopia.
Images made with Gemini, code written with Claude.
Mod loader: BepInEx 5.4.23.6, free software (LGPL 2.1), unmodified:
https://github.com/BepInEx/BepInEx
