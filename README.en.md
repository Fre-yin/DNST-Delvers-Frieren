# Dungeon Settlers Delvers: Frieren

[Deutsch](README.md) | **English**

Frieren is an optional character pack for Dungeon Settlers Delvers. You can recruit her as a unique elven mage in Custom Expedition or through the guild. She has her own biography and portraits, the legendary Elven Archmage background, and the Booklover trait. Her story follows her search for rare spells into the awakened dungeon core.

**Version 0.5.3 requires Delvers Core 0.5.4.** Install both together, Core first. Download `DelversFrieren-0.5.3-BepInEx.zip` from [Releases](../../releases). Version 0.5.3 is for BepInEx only; the MelonLoader versions up to 0.4.1 are being archived. GitHub's automatically generated source archives cannot be installed as mods.

## Frieren in the game

Frieren can appear in Custom Expedition and the guild pool. The guild charges technique books instead of gold. Her price is one book for each started 150 gold of the usual guild price, with a minimum of one book. Core prevents rerolls from creating her more than once as a unique candidate. Once you have recruited her in a campaign, the game remembers this even if she dies and does not generate another Frieren.

The legendary Elven Archmage background replaces her ordinary Mage background. It lets her use fire, water, and nature magic with the appropriate staffs. It raises her maximum energy by 50 and her cooldown reduction by 20, while reducing her physical damage by 40. Her main skill trees are Fire, Water, and Nature Magic. Her secondary trees are Burst, Tide, and Harmony. These spells come from the game; the package contains no copied spell art.

She also has her own spell, Zoltraak. From a turning magic circle she channels a beam for three seconds that strikes the first enemy in a line with 15 hits of 40% of her magic attack each. Part of every hit surely strikes the head. An obstacle in the way catches the beam; destructible obstacles take the damage, including your own buildings, trees and ore. Each hit adds a stack of Zoltraak Break, which lowers physical and magic resistance for 12 seconds, up to 30 stacks. Stun or unconsciousness interrupts the spell. After it, Zoltraak needs 10 seconds to be ready again. Casting, the shot and the beam have their own sounds. Frieren also learns Zoltraak in existing campaigns the next time they are loaded.

Frieren starts between levels 1 and 8, depending on the candidate level. Her base attributes are Intelligence 17, Willpower 16, Strength 11, Constitution 12, Agility 12, and Perception 13. Intelligence and Willpower have Genius talents, Strength has Poor, and the remaining attributes have Moderate. Higher starting levels use fixed rolls through the game's normal level progression. Her clothing, headgear, and fire staff improve across three equipment tiers. The game then calculates her guild price.

Booklover is an ordinary individual trait. When a character with this trait uses a technique book from their inventory, the book is consumed. They receive two main skill points, two secondary skill points, and four extra mood points for 20 minutes. Characters from the game's races can also receive Booklover through their usual trait pools. It gives no passive skill point or sleep bonus.

The package includes twelve PNG files and three sounds: two portraits, the images for Elven Archmage and Booklover, eight original images for Zoltraak (icon, break icon, magic circle, light impulse, beam, rings, light point, and impact), and the sounds for casting, the shot, and the beam. Frieren's character in the game world uses art from your installed game. That art and the working files are not included. New candidates receive her biography immediately. On older saves, Frieren fills in a blank biography but leaves any custom text intact.

## Requirements and installation

1. You need Windows x64, Dungeon Settlers DS_B.0.4.42 (Steam build 27594528), and Delvers Core 0.5.6. For DS_B.0.4.41, use Delvers Core 0.5.4 or 0.5.5.
2. Install BepInEx 6 for Unity IL2CPP x64 (tested with 6.0.0-be.788). If you used MelonLoader before, first remove the old Core and Frieren files from `Mods/` and `UserLibs/`.
3. If you used an older version of Frieren, remove `DungeonSettlersFrierenPortrait.dll` from `BepInEx/plugins/`, `Mods/`, or `UserLibs/`.
4. Back up your saves and extract the ZIP into the game folder. With BepInEx, both DLLs go in `BepInEx/plugins/DungeonSettlersDelvers/`, with the images and sounds in its `Frieren/` subfolder.

From 0.4.0 on, Frieren's saved keys use a new prefix. Frieren converts older saves automatically when they load. Once you save with 0.4.0, the save no longer loads completely with Frieren 0.3.x. From 0.5.0 on, the save holds Zoltraak. Such a save no longer loads cleanly with Frieren 0.4.x or without Frieren, and Core then blocks saving.

Extended Hotbar is optional. DS_B.0.4.42 needs 1.0.5, DS_B.0.4.41 needs 1.0.4. With 1.0.2, normal campaigns loaded together with Core and Frieren on DS_B.0.4.29 under both loaders. This does not confirm compatibility with every other combination of mods.

## Testing and rights

The separate source package built against Core for BepInEx with no warnings or errors, and 134 checks of Frieren's rules passed. For 0.5.0, test saves were loaded, saved, and loaded again on DS_B.0.4.29 under BepInEx, together with Core's data and Extended Hotbar 1.0.2. Frieren cast Zoltraak: the beam appeared, left again after the channel, and the cooldown started. For 0.4.1, test saves with the old keys and with missing fixed traits were loaded, saved, and loaded again on DS_B.0.4.29 under both loaders. Frieren's starting equipment, Extended Hotbar 1.0.2, and Core's protection against damaged saves were checked as well. For 0.4.0, saves with the old keys and with missing fixed traits were loaded and saved under both loaders; afterwards only the new keys and all three fixed traits were stored. Under MelonLoader and BepInEx, a new Custom Expedition with Frieren as a starting character and loading an existing campaign with Frieren were checked in game. Her biography was checked in the recruitment window under MelonLoader. A normal campaign also loaded under BepInEx, where an older blank Frieren biography was filled in. Under both loaders, a character with Booklover also read a technique book and ate a food item, both without a warning in the log. Quickload and further cases involving older saves have not yet been fully checked in game.

Original code and documentation are MIT licensed. Frieren, Dungeon Settlers, characters, designs, game art used as a reference, and trademarks are excluded. See [LICENSING.txt](LICENSING.txt) and [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md). This is an unofficial community project and is not made by CanOpener. For source build instructions, see [BUILDING.en.md](BUILDING.en.md).
