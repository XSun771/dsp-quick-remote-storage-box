# Quick Remote Storage Box · 快捷远程储物箱

**打开任意星球的储物箱；严格按首次打开时间排序访问记录，支持起名和定位，并保留上次看到的物料。**

Quick Remote Storage Box 是一个独立 BepInEx 插件。它受到 [RemoteStorage 1.7.0](https://thunderstore.io/c/dyson-sphere-program/p/privat_mod/RemoteStorage/) 的启发，制作过程中对其 UI、交互和实现有大量参考。感谢 privat_mod 提供的灵感和 UI。插件不加载 `RemoteStorage.dll`，也不依赖原 [RemoteStorage] 的文件。

- 版本：`1.0.1`
- 插件 GUID：`top.valiantxavier.quick-remote-storage-box`
- 测试环境：Dyson Sphere Program `0.10.35.29659`，BepInEx `5.4.23.3`
- 仓库：<https://github.com/XSun771/dsp-quick-remote-storage-box>
- 许可证：本项目代码使用 MIT（另见 [LICENSE](LICENSE) 和 [ACKNOWLEDGEMENTS.md](ACKNOWLEDGEMENTS.md)）

## 为什么加入这三个功能

这三项新增功能来自我在实际游戏中的痛点：

- **Visited / 远程访问过的**：当我用一个箱子做缓冲时，它会在“有 1 个物品”和“空”之间来回切换，在 mod 的分类页签里反复出现/消失，使后面的箱子移位，很容易点错。Visited 严格按首次被点开的时间升序排列，不受内容变化影响；缓冲箱被打开过后会稳定留在原来的位置。
- **自定义名称**：需要远程访问的箱子多起来后，找我用作“物料仓库”的箱子很麻烦；起名后，也能一眼分辨它是物料仓库，还是我之后要用来取物的箱子。
- **定位**：我设定用来取物的箱子找不到时，排查问题最费时的是找到它在哪里。定位会在同星球标出游戏原生目的地标记；在其他星球或太空时，会告诉我要前往的星系和星球。

![Visited 页签和右键菜单](docs/screenshots/visited-menu.png)

*Visited 页签；右键菜单提供重命名、定位和移出访问记录。*

![自定义名称界面](docs/screenshots/custom-name.png)

*自定义名称界面；有明确的取消和保存按钮。*

## 额外用法：早期运钛，少当几趟“托钛天王”

游戏初期到异星采钛时，不必每趟都为了卸货飞回母星：先在母星摆好接收钛矿的储物箱，飞到异星后，通过本 mod 远程打开母星的储物箱，把采到的钛矿存进去。人可以留在异星继续采，钛矿则不断回到母星仓库，省下往返飞行和反复腾背包的时间。

*这是远程存取带来的便利，不是自动采集或自动运输；它节省的是反复飞行和整理物品的时间。本 mod 只扫描已加载的星球，母星工厂需处于已加载状态。*

## 功能

### 远程储物箱与掉落物

- 扫描所有已加载星球的储物箱，按 **建筑 / 原材料 / 混合 / 空箱** 分类。
- 点击储物箱格子，打开游戏原生 `UIStorageWindow`；取放、拆分、排序、过滤器、自动化输入限制和物品图标都使用游戏原版逻辑。
- 显示储物箱数量、物品图标拼合、空箱、按物品格位排序。
- 面板可以拖动、缩放并记住位置和尺寸。
- 设置按钮可切换“显示所有星球”和“只显示当前星球”。
- **建筑掉落 / 材料掉落** 页签把地面掉落物按物品种类汇总；点击格子拿取当前显示范围内该种类的全部地面掉落，支持 `全部拿取`。拿取、背包满时掉在脚下、沙土进入沙土池等行为沿用游戏原版逻辑。
- 面板在游戏暂停或打开全屏界面时自动隐藏。
- 配置 `Drops.KeepEnemyDrops` 可阻止黑雾地面掉落自动消失（默认关闭）。

### 远程访问过的 / Visited

- 固定为页签栏第一位，每次打开面板默认选中。
- 只显示通过本 mod 成功打开过的设备，严格按首次被点开的时间升序。
- 显示已访问的空箱；`ShowEmptyBoxes = false` 不会隐藏该页签里的空箱。
- 右键菜单提供“移出访问记录”；移出只清除访问记录，不改变分类、名称或物料历史。
- 页签受“显示所有星球 / 只显示当前星球”设置过滤；数据库清理不受显示过滤影响。

### 自定义名称

- 所有设备页签都可以右键“重命名”。
- 名称输入框预填当前名称，支持 30 个 Unicode 文本元素。
- 点击输入框外部只失焦，不关闭名称界面、不提交；重新聚焦后可继续编辑。
- 名称界面有明确的 **保存** / **取消** 按钮。
- Enter、Esc、名称窗口关闭按钮、保存按钮、主面板关闭、再次重命名其它设备都会提交当前名称；只有“取消”丢弃修改。
- 关闭整个游戏时不保存未提交的名称草稿。
- 游戏没有原生仓储改名接口，名称保存在本 mod 的每存档数据库中；不会改变游戏设备的原生标题。

### 悬浮提示与物料历史

- 悬浮设备格显示自定义名称（如有）和当前物料名称；不显示数量。
- 每个物料使用当前游戏语言的名称，按 `ItemProto.GridIndex` 顺序排列，单个 ASCII 空格分隔。
- 当前为空箱时显示上次非空物料列表，并在开头加上：
  - 中文：`（之前） `
  - 英文：`(previously) `
- 前缀不计入 30 个文本元素；超过 30 个文本元素时截断并追加 ASCII `...`。
- 只保留最近一次非空物料列表；数据库保存完整物品 ID 数组，显示时再按当前语言解析名称。

### 定位

- 所有设备页签都提供右键“定位”。
- 玩家和目标设备在**同一星球**：调用游戏原生 `UIGlobemap.SetLocationTracking` 生成目的地标记，设置成功后自动关闭本 mod 面板；不自动打开行星视图。
- **不同星球**或玩家在**太空**：只显示文字提示，面板保持打开；提示包含星系名和星球显示名：
  - 中文：`请前往 {星系名} - {星球名}`
  - 英文：`Please travel to {Star System} - {Planet}`
- 目标设备不存在时显示提示，并在完整全量扫描确认后清理其数据库记录。
- 不维护自己的标记状态，不持续追踪目标，也不在后台检查。
- 定位提示显示在面板底部，约 10 秒后自动消失。

> 原版星球显示名通常已经包含星系名（例如 `杜鹃座β - 1号星`），因此实际提示中可能同时看到两处星系名。这是直接使用游戏原生显示名的结果。

## 安装

需要 **BepInEx 5**（例如 `xiaoye97-BepInEx`）。

1. 关闭游戏。
2. 如果已安装 **[RemoteStorage]**，先备份并禁用它。两者同时启用会出现两个储物箱面板和相同/相近的热键冲突。
3. 将发布包解压到游戏根目录，使路径为：

   ```text
   BepInEx\plugins\QuickRemoteStorageBox\QuickRemoteStorageBox.dll
   ```

4. 启动游戏。默认热键为 **F9**；如需沿用旧版物理 **Alt+1**，可在配置中把 `General.Hotkey` 设为 `Alpha1 + LeftAlt`。

首次启动后生成：

```text
BepInEx\config\top.valiantxavier.quick-remote-storage-box.cfg
```

## 使用

- 按热键打开/关闭面板；Esc 只关闭本 mod 面板，不会连带打开游戏暂停菜单。
- 顶部页签依次为：`远程访问过的 / Visited`、分类页签（`建筑 / 原材料 / 混合 / 空箱`）、`建筑掉落 / 材料掉落`。
- 点储物箱格子：通过游戏原生窗口远程打开该箱子；本 mod 面板关闭。
- 右键储物箱格子：重命名 / 定位；在 Visited 中另有“移出访问记录”。
- 设置按钮：切换显示所有星球或只显示当前星球。

## 配置

配置文件位于 `BepInEx\config\top.valiantxavier.quick-remote-storage-box.cfg`。

| 配置项 | 默认值 | 说明 |
| --- | --- | --- |
| `General.Hotkey` | `F9` | 面板热键；旧版物理 Alt+1 可配置为 `Alpha1 + LeftAlt` |
| `General.Language` | `auto` | `auto` / `zh` / `en` |
| `General.RefreshHz` | `60` | 面板可见时的界面刷新频率，1–240 |
| `General.ShowEmptyBoxes` | `true` | 分类页签是否显示空箱；Visited 始终显示已访问的空箱 |
| `General.ShowAllPlanets` | `true` | `true`：所有星球；`false`：当前星球 |
| `Drops.SortByCount` | `false` | 掉落物页按数量降序，否则按物品格位排序 |
| `Drops.KeepEnemyDrops` | `false` | 阻止黑雾地面掉落自动消失 |
| `Window.X` / `Window.Y` | `-1` | 面板位置；`-1` 自动居中 |
| `Window.W` / `Window.H` | `798` / `580` | 1080p 基准面板尺寸 |

## 存档数据

每个存档有独立的 JSON：

```text
BepInEx\config\top.valiantxavier.quick-remote-storage-box\saves\<saveName>.json
```

```json
{
  "schemaVersion": 1,
  "save": "<saveName>",
  "devices": {
    "103:34": {
      "customName": "",
      "firstAccessUtc": "2026-12-17T00:00:00.0000000+00:00",
      "lastNonEmptyItemIds": [2203]
    }
  }
}
```

- 设备键沿用原版 [RemoteStorage] 的仓储身份：`planetId:storageId`。
- 因此，储物箱被拆除后新箱子复用同一 `storageId`，旧名称/访问记录/物料历史会跟随新箱子；这是已知限制。
- `customName` 最长 30 个文本元素。
- `firstAccessUtc` 只在通过本 mod 打开设备时设置；移出访问记录时清除。
- `lastNonEmptyItemIds` 保存最近一次非空内容；只观察到空内容不会覆盖已有历史。
- 写入使用临时文件和 `.bak` 原子替换；损坏文件会隔离保留。
- 没有名称、访问记录且从未观察到非空的设备不写入数据库。

### 数据更新时机

1. 打开本 mod 面板：全量扫描并刷新内容、清理确认缺失的记录；
2. 鼠标进入一个新的储物格：更新该设备内容；
3. 通过本 mod 成功打开设备：记录访问并更新内容；
4. 本 mod 打开的原生储物箱窗口关闭：再读取目标内容并更新；
5. 关闭本 mod 面板：全量扫描并刷新、清理。

以下情况**不写数据库**：

- 面板自动 UI 刷新；
- 持续悬停同一设备格；
- 退出游戏（也不提交未保存的名称草稿）；
- 面板未打开时的后台检查。

数据库清理只在完整全量扫描确认设备确实不存在时进行；未加载星球、显示范围过滤、扫描不完整都不会被当作设备缺失。

## 已知限制

- 游戏没有原生仓储改名接口；名称为本 mod 独立数据，不会改变游戏存档里的建筑名称。
- `planetId:storageId` 在拆除/重建并复用 `storageId` 时不能区分新旧设备；已按需求接受该限制。
- 不重新实现旧版本 [RemoteStorage] 中已经被移除、当前 UI 没有入口的搜索、分类/星球过滤、远程手持/背包搬运功能。
- 沿用原版范围：只扫描 `FactoryStorage.storagePool` 中的实体仓储；物流塔/储液罐库存不在列表范围内。战场分析基站属于通用仓储设备并保留支持。
- 定位提示使用游戏原生星系名和星球显示名，可能出现星系名重复。
- 定位文字提示约 10 秒后自动消失，但面板不会自动关闭。
- 面板只在本 mod 界面中显示的设备上提供定位；不提供后台追踪。
- 在太空时，如果目标星球工厂尚未加载，不会把加载状态误判为设备消失。

## 从源码构建

需要 .NET Framework 4.8 参考程序集、支持 C# 9 的 Roslyn `csc.exe` 和游戏程序集。

```powershell
$env:DSP_GAME_DIR = 'E:\Games\SteamGames\steamapps\common\Dyson Sphere Program'
$env:CSC_EXE = 'C:\path\to\csc.exe'
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\build.ps1
```

输出：

```text
bin\QuickRemoteStorageBox.dll
```

开发阶段、审计和测试记录位于 [docs/plans/](docs/plans/)。

## 验证记录

本版本依次完成阶段 0 到阶段 6。详细审计、测试结果、截图和限制保存在 [docs/plans/](docs/plans/)。

最终回归覆盖了：

- 无原版 [RemoteStorage] 环境、`Alt+1` 热键、默认 Visited 页签；
- 英文菜单/提示/名称界面；
- 异星球定位提示、同星球原生标记与自动关闭面板；
- 非 Visited 页签菜单；
- 缺失设备清理与太空状态定位提示；
- 原生储物箱打开；
- 测试存档/配置恢复。

## 许可与鸣谢

- 本项目代码采用 MIT 许可证；见 [LICENSE](LICENSE)。
- 感谢 [RemoteStorage 1.7.0](https://thunderstore.io/c/dyson-sphere-program/p/privat_mod/RemoteStorage/) 的作者 **privat_mod** 提供的灵感和 UI；本项目在制作过程中对它有很大的参考。
- 本项目是独立项目；原 [RemoteStorage] 的源码或素材未包含在本仓库或发布包中。
- 详见 [ACKNOWLEDGEMENTS.md](ACKNOWLEDGEMENTS.md)。

## English

Quick Remote Storage Box is an independent BepInEx mod inspired by [RemoteStorage 1.7.0](https://thunderstore.io/c/dyson-sphere-program/p/privat_mod/RemoteStorage/) by **privat_mod**. We thank privat_mod for the inspiration and UI; this project referenced [RemoteStorage] extensively during development. No source code or assets from the original mod are included.

### Why these three additions

These three additions target pain points I hit while playing:

- **Visited, strictly ordered by first-open time.** A box I used as a buffer alternated between containing one item and being empty. In the category tabs it kept appearing and disappearing, shifting the boxes after it and making misclicks easy. The Visited list is strictly ordered by first-open time and is not reordered when contents change, so an opened buffer box stays in its position.
- **Custom names.** After remote-access boxes accumulated, finding the boxes I used as material warehouses became a chore. Names also make it obvious which boxes I set aside for later item pickup.
- **Locate.** When a box I relied on for item pickup went missing, finding where it was took a long time while troubleshooting. Locate sets the game's native destination marker on the same planet, or tells me which star system and planet to travel to.

### Early-game titanium bonus

In the early game, set up receiving storage boxes on your home planet, fly to the titanium planet, and open those home-planet boxes through this mod to deposit the titanium you mine. You can keep mining on the titanium planet while the ore goes back into your home-planet storage, saving repeated flights and inventory shuffling.

*This is remote storage access, not automatic mining or transport; it saves repeated flights and item handling. The mod scans loaded planets, so the home-planet factory must be loaded.*

### Features

- **Visited** tab first and selected by default, strictly ordered by first-open time; only devices opened through this mod; empty visited boxes remain visible.
- Custom device names (30 text elements), editable via right-click. Clicking outside the name field only blurs it; Save/Enter/Esc/window close commit, Cancel discards. Names are stored in the mod's per-save database.
- Hover tooltips show the custom name and the current material names (no counts, single-space separated, sorted by `ItemProto.GridIndex`). Empty boxes show the last non-empty list prefixed with `(previously) `. Overflow beyond 30 text elements is truncated with ASCII `...`.
- Right-click **Locate** on every storage tab. On the same planet it sets the native destination marker and closes the panel. On another planet or in space it shows `Please travel to <Star System> - <Planet>` and keeps the panel open. It never opens the planet view and does not track the target continuously.
- Storage data is stored per save under `BepInEx\config\top.valiantxavier.quick-remote-storage-box\saves\<saveName>.json`. Database updates happen only when the panel opens/closes, on a new hovered cell, after a successful mod open, and when a mod-opened native storage window closes. No background scans and no exit writes.

Install by extracting the release package into the game folder:

```text
BepInEx\plugins\QuickRemoteStorageBox\QuickRemoteStorageBox.dll
```

Requires BepInEx 5. Remove or disable the old [RemoteStorage] first; do not run both. Default hotkey is **F9**; the old physical **Alt+1** can be configured as `Alpha1 + LeftAlt`. The full English behavior, configuration, data format, limitations, and build/test notes are the same as the Chinese sections above. See [LICENSE](LICENSE) and [ACKNOWLEDGEMENTS.md](ACKNOWLEDGEMENTS.md).

[RemoteStorage]: https://thunderstore.io/c/dyson-sphere-program/p/privat_mod/RemoteStorage/
[RemoteStorage 1.7.0]: https://thunderstore.io/c/dyson-sphere-program/p/privat_mod/RemoteStorage/
