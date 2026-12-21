![Snowtopia Economy](banner.jpg)

# Snowtopia Economy

A mod that brings money to **Snowtopia**: everything you build has a price, and your resort earns its living from its skiers.

> **Languages:** English and French. The mod follows the game's language, and the installer follows Windows.

## Install

You need Snowtopia on Steam, on Windows (tested with game version 1.1.1).

1. At the top of this page, click the green **Code** button, then **Download ZIP**.
2. Close the game and extract everything you downloaded.
3. Double-click `INSTALLER.bat`. It finds the game by itself.
4. Start Snowtopia from Steam: your balance appears in the top left corner.

Windows may show a warning because the file comes from the Internet. You can also install by hand: copy the contents of the `fichiers` folder next to `Snowtopia.exe`.

Full help (manual install, saves, troubleshooting): [README.txt](README.txt) · [en français](LISEZMOI.txt)

## How it works

![The mod's Finances window](preview.jpg)

| What earns money | What costs money |
|---|---|
| Ski passes, at the price you choose | Lifts, slopes, buildings, decorations |
| Services: drinks, meals, massages... | Research and lift upgrades |
| A bonus when a skier leaves happy | Wages and upkeep, every hour |

- You start with €25,000. Existing saves get a budget based on their reputation.
- Click your balance or press **F7** to open the Finances window: daily report, ski pass price and loans.
- Demolishing refunds 50% of the price, or 100% if construction isn't finished.
- If your ski pass is too expensive, fewer skiers will come.

You can adjust the difficulty in `BepInEx\config\snowtopia.economy.cfg`, created the first time you start the game.

## Uninstall

Delete `BepInEx\plugins\SnowtopiaEconomy` in the game folder. No original game file is modified.

## For developers

The code is in [`code_source`](code_source). With the .NET SDK, and BepInEx installed in the game:

```
dotnet build code_source -c Release -p:GameDir="C:\path\to\Snowtopia"
```

The rules and balancing are described in the [design document](CAHIER_DES_CHARGES.md) (in French).

## Credits

Unofficial mod, not affiliated with Tea For Two, the studio behind Snowtopia. Images made with Gemini, code written with Claude.
The `fichiers` folder includes [BepInEx](https://github.com/BepInEx/BepInEx) 5.4.23.6, unmodified, under the LGPL 2.1 license.
