# Changelog

## 1.0.1 — 2026-12-18

文档与元数据更新；核心玩法与 1.0.0 相同。

- Manifest 简短描述改为中英双语，并加入早期运钛卖点。
- README 的“为什么加入这三个功能”章节加入两张截图，并继续强调 Visited 严格按首次打开时间排序、自定义名称、定位及对应的实际游戏痛点。
- README 补充早期异星运钛的用法：在母星准备接收箱，在异星远程存入钛矿，少当几趟“托钛天王”。
- 删除所有针对 [RemoteStorage 1.7.0] 的许可证陈述，改为鸣谢其提供的灵感和 UI，并将可点击的原 mod 提及链接到其发布页。
- `THIRD-PARTY-NOTICES.md` 更名为 `ACKNOWLEDGEMENTS.md`；旧路径保留跳转。
- GitHub README 与发布文档同步更新。

### English

Documentation and metadata update; gameplay is unchanged from 1.0.0.

- The manifest description is now bilingual (English + Chinese) and includes the early-game titanium benefit.
- The README's "Why these three additions" section now includes two screenshots and continues to highlight the strictly first-open-ordered Visited list, custom names, and Locate with the real pain points they solve.
- The README now explains an early-game titanium use case: prepare receiving boxes at home, then deposit mined titanium remotely while on the titanium planet, cutting down on repeated trips.
- All license statements about [RemoteStorage 1.7.0] were removed; the docs now thank privat_mod for the inspiration and UI and link clickable [RemoteStorage] references to its Thunderstore page.
- Renamed `THIRD-PARTY-NOTICES.md` to `ACKNOWLEDGEMENTS.md`; the old path remains as a redirect.
- Synced the documentation across the repository and release packages.

## 1.0.0 — 2026-12-17

首个独立版本。受到 [RemoteStorage 1.7.0](https://thunderstore.io/c/dyson-sphere-program/p/privat_mod/RemoteStorage/)（作者 privat_mod）的启发，本项目在制作过程中对它的 UI 和实现有大量参考。在其功能范围上增加远程访问记录、自定义名称、物料历史提示和定位。

新增的 Visited、自定义名称和定位针对实际游戏痛点：缓冲箱在“有 1 个物品/空”间切换，导致分类列表中的格子反复出现、消失并使后面的箱子移位，容易点错；远程箱子多了以后很难找到物料仓库；起名后能分辨之后要用来取物的箱子；用来取物的箱子找不到时，排查定位耗时很长。Visited 严格按首次被点开时间排序，使打开过的缓冲箱位置稳定。

### 新功能

- **Visited / 远程访问过的** 页签：
  - 固定为第一个页签，每次打开面板默认选中；
  - 只包含通过本 mod 成功打开过的设备，严格按首次被点开的时间升序；
  - 显示已访问的空箱，不受 `ShowEmptyBoxes` 影响；
  - “移出访问记录”只清除访问记录，保留分类、名称和物料历史。
- **自定义名称**：
  - 所有设备页签可右键重命名；
  - 预填名称、30 个 Unicode 文本元素上限、保存/取消按钮；
  - 点击输入框外部只失焦；Save/Enter/Esc/关闭窗口/关闭面板保存，Cancel 丢弃；
  - 名称保存在每存档数据库中，不修改游戏原生设备标题。
- **悬浮提示与物料历史**：
  - 显示名称行和当前物料名称，无数量；
  - 按 `ItemProto.GridIndex` 排序，单空格分隔；
  - 空箱显示最近一次非空物料列表，前缀为 `（之前） ` / `(previously) `；
  - 30 个文本元素限制和 ASCII `...` 截断，前缀不计入；
  - 数据库保存完整物品 ID 数组。
- **定位**：
  - 所有设备页签右键“定位”；
  - 同星球调用原生 `UIGlobemap.SetLocationTracking`，成功后关闭面板；
  - 异星球/太空显示包含星系名和星球显示名的文字提示，面板保持打开；
  - 不自动打开行星视图，不持续追踪；
  - 目标缺失时显示提示，仅在完整全量扫描确认后清理记录。
- **数据库更新时机**：面板打开、新设备格悬停、成功打开设备、原生窗口关闭、面板关闭。自动 UI 刷新和退出游戏不写数据库；退出也不保存未提交的名称草稿。

### 对等与修复

- 保留 [RemoteStorage 1.7.0] 的储物箱分类、原生窗口打开、掉落物汇总/拿取、刷新、显示范围、窗口拖放/缩放/记忆和配置项。
- 新 mod 与原 [RemoteStorage] 的 GUID、配置文件和数据库独立；两者不能同时启用。
- 保留测试确认的交互修复：Esc 只关闭本 mod 面板，不连带打开游戏暂停菜单。
- 注意：游戏没有原生仓储改名 API；`planetId:storageId` 键在储物箱拆除并复用 `storageId` 时不能区分新旧设备。这两项是已确认的限制。

### 兼容性与验证

- 测试环境：Dyson Sphere Program `0.10.35.29659`，BepInEx `5.4.23.3`。
- 阶段 0–6 的审计、测试、截图和限制见 `docs/plans/`。
- 最终回归在无原版 [RemoteStorage] 的安装环境中进行，验证了默认 Visited、Alt+1 热键、英文界面、缺失设备清理、太空状态定位提示、同/异星球定位、原生储物箱打开和测试数据恢复。
- 本地新 mod 配置仅把热键覆盖为 `Alpha1 + LeftAlt`，其余采用默认值。

### English

Initial standalone release. Inspired by [RemoteStorage 1.7.0](https://thunderstore.io/c/dyson-sphere-program/p/privat_mod/RemoteStorage/) by **privat_mod**; this project referred extensively to its UI and implementation during development. New features:

The Visited list, custom names and Locate target practical pain points: a buffer box alternating between one item and empty keeps appearing/disappearing in category lists and shifts the boxes after it, making misclicks easy; once remote-access boxes grow, finding material-warehouse boxes is difficult; naming distinguishes boxes set aside for later item pickup; and when a pickup box goes missing, locating it during troubleshooting takes a long time. Visited keeps opened buffer boxes in a stable first-open-order position.

- **Visited** tab first and selected by default, strictly ordered by first-open time; only devices opened through this mod; visited empty boxes remain visible; removing access preserves categories, name and material history.
- **Custom names** via right-click, 30 Unicode text elements, explicit Save/Cancel, blur-only outside clicks, commit on Save/Enter/Esc/window or panel close, discard only on Cancel. Names live in the mod's per-save database because the game has no native storage rename API.
- **Hover tooltips** with name plus current material names (no counts, single spaces, `ItemProto.GridIndex` order); empty boxes show the last non-empty list prefixed `(previously) `; 30-text-element limit with ASCII `...` truncation, prefix excluded.
- **Locate** on every storage tab: same planet sets the native `UIGlobemap.SetLocationTracking` destination marker and closes the panel; another planet or space shows `Please travel to <Star System> - <Planet>` and keeps the panel open. No automatic planet view and no continuous tracking. Missing devices are shown and cleaned only after a complete all-factory scan.
- **Database writes** only on panel open, new hovered cell, successful mod open, mod-opened native window close, and panel close. No automatic UI refresh writes, no exit writes, no background scanning.
- Preserves the [RemoteStorage 1.7.0] parity features, including storage tabs, native windows, drop pages, display scope, refresh rate, window geometry and settings.
- Known limitations: `planetId:storageId` reuse after a storage box is dismantled and rebuilt; no native rename API; inherited storage scan scope; locate text may repeat the star name because the game's planet display name includes it.
- Default hotkey is `F9`; the local installation overrides it to `Alpha1 + LeftAlt`.

[RemoteStorage]: https://thunderstore.io/c/dyson-sphere-program/p/privat_mod/RemoteStorage/
[RemoteStorage 1.7.0]: https://thunderstore.io/c/dyson-sphere-program/p/privat_mod/RemoteStorage/
