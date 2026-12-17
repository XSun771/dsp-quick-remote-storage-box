# Quick Remote Storage Box

**Open storage boxes on any planet, keep a visited list, review last-seen materials, name and locate devices, and collect ground drops.**

Quick Remote Storage Box is an independent reimplementation of **RemoteStorage 1.7.0** by **privat_mod** (MIT). It keeps the original remote-storage browser, native storage windows and ground-drop warehouse, and adds **Visited**, custom names, material history and device location tracking.

> **Do not enable the original RemoteStorage at the same time.** Both mods create a storage panel with the same default **F9** hotkey. Disable or uninstall the old mod before using this one.

## Screenshots

![Visited tab and storage context menu](https://raw.githubusercontent.com/XSun771/dsp-quick-remote-storage-box/main/docs/screenshots/visited-menu.png)

*Visited tab. Right-click a device for Rename, Locate or Remove from visited.*

![Custom name editor](https://raw.githubusercontent.com/XSun771/dsp-quick-remote-storage-box/main/docs/screenshots/custom-name.png)

*Custom name editor with explicit Cancel and Save buttons.*

## Features

### Storage browser and ground drops

- Scan storage boxes on loaded planets and browse them in **Buildings / Materials / Mixed / Empty** tabs.
- Click a storage cell to open the game's native `UIStorageWindow` for that device. Taking, putting, splitting, sorting, filters and automation limits are the vanilla storage logic.
- **Bldg drops / Mat drops** tabs aggregate ground drops by item type; take one item type or use **Take all**. Overflow and item handling follow the game's normal rules.
- Resizable panel with remembered position/size, display scope toggle, refresh-rate setting and optional black-fog drop preservation.

### Visited / 远程访问过的

- First tab, selected every time the panel opens.
- Shows only devices successfully opened through this mod, ordered by first access time.
- Visited empty boxes stay visible even when `ShowEmptyBoxes` is off.
- **Remove from visited** clears only the access record; categories, names and material history are preserved.

### Custom names and material history

- Right-click any storage device to rename it. Names are limited to 30 Unicode text elements.
- The name editor pre-fills the current name. Clicking outside the field only blurs it; **Save**, **Enter**, **Esc**, closing the name window or closing the main panel commits; **Cancel** discards.
- Hover tooltips show the custom name (if any) and current material names, with no counts, sorted by `ItemProto.GridIndex` and separated by a single space.
- Empty boxes show the last non-empty material list prefixed with `(previously) `. The prefix is not counted toward the 30-text-element limit; longer lists end with ASCII `...`.
- The game has no native storage rename API, so names and material history are stored in this mod's per-save database.

### Locate

- Right-click any device and choose **Locate**.
- On the same planet, the game's native destination marker is set and the panel closes.
- On another planet or in space, the panel stays open and shows `Please travel to <Star System> - <Planet>`.
- The planet view is never opened automatically, and the target is not tracked continuously.
- A missing target is reported; its database record is removed only after a complete all-factory scan confirms it is gone.

## Installation

Requires **BepInEx 5**.

### Thunderstore Mod Manager

Install this package from the Dyson Sphere Program community. The BepInEx 5 dependency is installed automatically.

### Manual installation

1. Install BepInEx 5.
2. Disable or remove the original RemoteStorage.
3. Extract the package contents into the game folder, producing:

   ```text
   BepInEx\plugins\QuickRemoteStorageBox\QuickRemoteStorageBox.dll
   ```

4. Start the game. Default hotkey: **F9**.

The original RemoteStorage's physical hotkey was `Alt+1`; set `General.Hotkey` to `Alpha1 + LeftAlt` in the config if you want the same key.

## Usage

- **F9** opens/closes the panel. Esc only closes this mod's panel and does not open the game pause menu.
- Top tabs: `Visited`, `Buildings`, `Materials`, `Mixed`, `Empty`, `Bldg drops`, `Mat drops`.
- Left-click a storage cell to open the native window; the mod panel closes.
- Right-click a storage cell for `Rename` / `Locate`; `Visited` also has `Remove from visited`.
- The settings button switches between all planets and the current planet.
- The panel hides while the game is paused or a full-screen interface is open.

## Configuration

Config file: `BepInEx\config\top.valiantxavier.quick-remote-storage-box.cfg`

| Key | Default | Description |
| --- | --- | --- |
| `General.Hotkey` | `F9` | Panel hotkey |
| `General.Language` | `auto` | `auto` / `zh` / `en` |
| `General.RefreshHz` | `60` | UI refresh rate while visible, 1–240 |
| `General.ShowEmptyBoxes` | `true` | Show empty boxes in category tabs; Visited always shows visited empty boxes |
| `General.ShowAllPlanets` | `true` | `true` = all planets; `false` = current planet |
| `Drops.SortByCount` | `false` | Sort drop tabs by count instead of item grid order |
| `Drops.KeepEnemyDrops` | `false` | Prevent black-fog ground drops from disappearing |
| `Window.X` / `Window.Y` | `-1` | Panel position; `-1` centers the panel |
| `Window.W` / `Window.H` | `798` / `580` | Panel size at 1080p baseline |

## Saved data

Each save has a separate file:

```text
BepInEx\config\top.valiantxavier.quick-remote-storage-box\saves\<saveName>.json
```

The DB stores the custom name, first access time and full last-non-empty item-ID list. Device keys use the original storage identity `planetId:storageId`.

The database is written when:

1. the mod panel opens;
2. a new storage cell is hovered;
3. the mod successfully opens a device;
4. a native storage window opened by the mod closes;
5. the mod panel closes.

It is not written by automatic UI refreshes, sustained hovering of one cell, or game exit. No background scanning is performed. Missing-record cleanup requires a complete scan and never uses display filtering as proof of absence.

## Known limitations

- Reusing a `storageId` after a storage box is dismantled and rebuilt cannot distinguish the old device from the new one; names/visits/history follow the new device. This is a known, accepted limitation.
- No native rename API: custom names exist only in this mod.
- Storage scan scope follows the original: boxes in `FactoryStorage.storagePool`; logistics-station and liquid-tank inventories are out of scope.
- Features that had already been removed by RemoteStorage 1.7.0 (search, category filters, remote hand/bag transfer) are not reimplemented.
- The native/planet display names can repeat the star name in Locate messages because the planet name already includes it.
- Locate text messages auto-dismiss after about 10 seconds; the panel itself remains open.
- Multiplayer/Nebula is not tested.

## Credits and license

- Behavior baseline: **RemoteStorage 1.7.0** by **privat_mod**, MIT. The original mod is available as a separate Thunderstore package.
- This is an independent rewrite; no source code or assets from the original are included.
- License: [MIT](https://github.com/XSun771/dsp-quick-remote-storage-box/blob/main/LICENSE). See [third-party notices](https://github.com/XSun771/dsp-quick-remote-storage-box/blob/main/THIRD-PARTY-NOTICES.md).
- Source and issue tracker: <https://github.com/XSun771/dsp-quick-remote-storage-box>

**Development note:** this project's code and documentation were produced with AI assistance and validated in-game before publication.

## 中文简介

**Quick Remote Storage Box** 是 **RemoteStorage 1.7.0**（作者 privat_mod，MIT）的独立重写版本。它保留远程开箱、原生储物箱窗口和掉落物汇总，并新增：

- **Visited / 远程访问过的**：固定第一页签、默认选中，只显示本 mod 打开过的设备，按首次访问时间排序；空箱仍显示；可移出访问记录。
- **自定义名称**：右键重命名，30 个文本元素上限，明确的保存/取消按钮；点击输入框外只失焦，取消才丢弃。
- **悬浮提示与物料历史**：显示名称和当前物料名称（无数量，按物品格位排序）；空箱显示 `（之前）` 列表；超长截断并加 `...`。
- **定位**：同星球使用游戏原生目的地标记并关闭面板；异星球/太空只显示包含星系名和星球显示名的文字提示；不自动打开行星视图，不持续追踪。
- **数据**：每存档独立 JSON，只在面板打开/关闭、进入新设备格、打开设备和原生窗口关闭时更新；不后台扫描，不在退出时写盘。

**安装**：在 Thunderstore Mod Manager 中安装本包时会自动安装 BepInEx 5 依赖。手动安装时，将此包的 `BepInEx` 文件夹解压到游戏根目录。**不要与旧 RemoteStorage 同时启用**。默认热键为 **F9**；如需沿用旧版物理 `Alt+1`，请把 `General.Hotkey` 设为 `Alpha1 + LeftAlt`。

**归属与许可**：行为基线为 privat_mod 的 RemoteStorage 1.7.0（MIT）；本项目为独立重写，不包含原项目源码或素材。完整配置、数据行为和限制见上方英文部分。

**开发说明**：本项目的代码和文档在 AI 协助下完成，并在发布前进行了游戏内验证。
