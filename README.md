# Calamity Thai Translation Mod

Full Thai translation for Calamity Mod - translates both item names and tooltips.

## Features

- ✅ Translates **item names** - "Absolute Zero" → "ศูนย์สัมบูรณ์"
- ✅ Translates **tooltips** - All item descriptions in Thai
- ✅ Translates **stats** - Damage, defense, etc. in Thai
- ✅ Works with tModLoader's native localization system
- ✅ No additional dependencies required

## File Structure
```
calamitytranslateth/
├── CalamityTranslateTH.cs (mod code)
├── build.txt (mod info)
└── Localization/
    └── en-US/ (Thai translation files - *.hjson)
        ├── Mods.CalamityMod.Items.Weapons.Melee.hjson
        ├── Mods.CalamityMod.Items.Weapons.Ranged.hjson
        └── ... (60 files total)
```

## How It Works

This mod uses tModLoader's built-in localization system by placing Thai translations in `en-US` files. When you set your game language to English, it will display the Thai translations instead.

## Requirements

- Calamity Mod
- tModLoader

## Installation

1. Download the mod from Steam Workshop or install manually
2. Enable the mod in tModLoader
3. Restart the game
4. All Calamity content will now be in Thai!
