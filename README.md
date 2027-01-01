<a id="readme-top"></a>

[![Contributors][contributors-shield]][contributors-url]
[![Forks][forks-shield]][forks-url]
[![Stargazers][stars-shield]][stars-url]
[![Issues][issues-shield]][issues-url]
[![MIT License][license-shield]][license-url]

<br />
<div align="center">
  <a href="https://github.com/jbs4bmx/SpecialSlots">
    <img src="./images/SSBanner.png" alt="Special Slots banner" width="640" height="320">
  </a>

  <h3 align="center">Special Slots</h3>

  <p align="center">Hold on to it all—with configurable allowlists for SPT.</p>

  [![ko-fi](https://ko-fi.com/img/githubbutton_sm.svg)](https://ko-fi.com/X8X611JH15)
</div>

## 📋 About The Project

**Type:** Client Mod & Server Mod<br />
**Disclaimer:** This mod is provided *as-is* with *no guarantee* of support.

You have three `SPEC` slots—Special Slots lets you open them up to all items by default, or narrow them down to specific categories and item IDs.

### Mod Compatibility

- **ServerValueModifier (SVM) custom pockets:** Compatible with limitations. Special Slots stay visible when using a 1-cell width per pocket across 4 pockets, or up to 3 pockets if total width stays at or below 4 cells. Wider pockets (for example, 2 cells each) can push Special Slots off-screen under the inventory panel.

### Pros and Cons

**Pros**
- Can accept any item when `AllItems` is enabled.
- Can hold containers for extra storage.
- Retains items on death except for the insurance caveat below.

**Cons**
- **Ammo / stackables:** Loose stacks (such as ammo) cannot be placed directly unless inside a container; no ETA for a fix.
- **Insurance:** Insured containers, weapons, or items in Special Slots still follow insurance rules on death—if an insured container holds loot when you die, you lose the contents and only the container is subject to return.

## 🎮 Getting Started

### Prerequisites

- A working **Escape from Tarkov** + **Single-Player Tushonka (SPT)** installation.

### Installation

For these steps, `[SPT]` is your SPT root folder (the directory containing your server/launcher executables and `BepInEx/`, not the client subfolder).

1. Download the latest release from [Releases](https://github.com/jbs4bmx/SpecialSlots/releases).
2. Extract the archive into `[SPT]` so the client and server files land in their respective directories.
3. Start the SPT server and wait until initialization completes.
4. Start the SPT launcher and launch the game.
5. Press `F12` in-game to open the BepInEx configuration menu for client-side toggles.

## ⚙️ Configuration

For the server-side mod:
  * Prior to starting the server, edit `config.jsonc` (Typically found in `[SPT]\SPT_Runtime\user\mods\SpecialSlots\config.jsonc`).

Server-side config contents:

```jsonc
{
  // Set to false to restrict slots using LimitedItems below.
  "AllItems": true,

  // Only evaluated when AllItems is false.
  "LimitedItems": {
    "Meds": false,
    "Firearms": false,
    "FoodAndDrink": false,
    "Throwables": false,
    "BarterItems": false,
    "Maps": false,
    "SecureContainers": false,
    "Containers": false,
    "Rigs": false,
    "Armors": false,
    "RepairKits": false,
    "CustomItems": false
  },

  // Only applied when AllItems is false and CustomItems is true.
  // Defaults: Wallet, WZ Wallet, Gingy keychain, Key Tool, Alyonka chocolate bar.
  "CustomIDsList": [
    "5783c43d2459774bbe137486",
    "60b0f6c058e0b0481a09ad11",
    "62a09d3bcf4a99369e262447",
    "59fafd4b86f7745ca07e1232",
    "57505f6224597709a92585a9"
  ]
}
```

For the client-side mod:
  * While in game, press `F12` to open the BepInEx menu.
  * Search for "Special Slots" in the menu and click on it to open its options.
    * You can toggle the mod functionality and adjust the frame interval used to hide/collapse container expansion in Special Slots.

## 🚗 Roadmap

- [x] Add Changelog
- [x] Improve slot expansion hide methods to encompass all containerized items

## 🚧 Contributing

Contributions, PRs, and Issues are welcome.

To aid in development:
1. Fork the repository.
2. Create a feature branch (`git checkout -b feature/AmazingFeature`).
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`).
4. Push to the branch (`git push origin feature/AmazingFeature`).
5. Open a Pull Request.

To suggest changes or report issues:
  * [GitHub Issues](https://github.com/jbs4bmx/SpecialSlots/issues)
  * [SS Mod Issues Page](https://sp-mod.com/mod/555/special-slots#issues)

If you want to support the project by supporting my caffeine addiction, you can buy me a coffee.<br />
[![ko-fi](https://ko-fi.com/img/githubbutton_sm.svg)](https://ko-fi.com/X8X611JH15)

## 🪧 License

Distributed under the MIT License. See `LICENSE.txt` for details.

## 👍 Acknowledgments

- Contributors: [Erabior](https://github.com/Erabior)

[contributors-shield]: https://img.shields.io/github/contributors/jbs4bmx/SpecialSlots.svg?style=for-the-badge
[contributors-url]: https://github.com/jbs4bmx/SpecialSlots/graphs/contributors
[forks-shield]: https://img.shields.io/github/forks/jbs4bmx/SpecialSlots.svg?style=for-the-badge
[forks-url]: https://github.com/jbs4bmx/SpecialSlots/network/members
[stars-shield]: https://img.shields.io/github/stars/jbs4bmx/SpecialSlots.svg?style=for-the-badge
[stars-url]: https://github.com/jbs4bmx/SpecialSlots/stargazers
[issues-shield]: https://img.shields.io/github/issues/jbs4bmx/SpecialSlots.svg?style=for-the-badge
[issues-url]: https://github.com/jbs4bmx/SpecialSlots/issues
[license-shield]: https://img.shields.io/github/license/jbs4bmx/SpecialSlots.svg?style=for-the-badge
[license-url]: https://github.com/jbs4bmx/SpecialSlots/blob/master/LICENSE.txt
[CSharp-url]: https://learn.microsoft.com/en-us/dotnet/csharp/
[VisualStudio-url]: https://visualstudio.microsoft.com/