# Changelog

## 1.0.1 — 2026-12-18

Documentation and metadata update; gameplay is unchanged from 1.0.0.

- The manifest description is now bilingual (English + Chinese) and includes the early-game titanium benefit.
- The README's "Why these three additions" section emphasizes the strictly first-open-ordered Visited list, custom names, and Locate, with the real pain points they solve.
- The README now explains the early-game titanium use case: keep receiving boxes at home and deposit mined titanium remotely from the titanium planet, reducing repeated trips.
- All license statements about [RemoteStorage 1.7.0] were removed; the docs now thank privat_mod for the inspiration and UI and link [RemoteStorage] references to its Thunderstore page.
- Renamed `THIRD-PARTY-NOTICES.md` to `ACKNOWLEDGEMENTS.md`; the old path remains as a redirect.

## 1.0.0 — 2026-12-17

Initial Thunderstore release. Inspired by [RemoteStorage 1.7.0](https://thunderstore.io/c/dyson-sphere-program/p/privat_mod/RemoteStorage/) by privat_mod; this project referred extensively to its UI and implementation during development.

The Visited list, custom names and Locate address practical pain points: a buffer box alternating between one item and empty causes entries to appear and disappear and shift boxes after it, leading to misclicks; finding material-warehouse boxes among many remote-access boxes is difficult; naming helps distinguish boxes set aside for later pickup; and finding a missing pickup box during troubleshooting is slow. Visited keeps opened buffer boxes in a stable first-open-order position.

### Added

- **Visited** tab, first and selected by default; lists devices opened through this mod in strict first-open order; visited empty boxes remain visible; access can be removed without deleting names, categories or material history.
- Custom storage names with a 30-text-element limit, explicit Save/Cancel controls, blur-only outside clicks, commit on Save/Enter/Esc/window/panel close, and discard only on Cancel.
- Hover tooltips showing the custom name and current material names without counts, sorted by `ItemProto.GridIndex` and separated by single spaces.
- Last non-empty material history for empty boxes, prefixed with `(previously) `; prefix excluded from the 30-text-element limit; overflow ends with ASCII `...`.
- Right-click **Locate** on all storage tabs. Same-planet targets set the game's native destination marker and close the panel; other planets and space show a travel prompt and keep the panel open. Planet view is not opened automatically and the target is not continuously tracked.
- Safe missing-device cleanup after a complete all-factory scan.
- Per-save JSON database with atomic writes and five defined update triggers.
- Bilingual English/Chinese interface strings for the new features.

### Preserved from [RemoteStorage 1.7.0]

- Storage tabs, native `UIStorageWindow` opening, category/icon/count behavior, and drop tabs with take/take-all behavior.
- Display scope, refresh rate, window drag/resize/memory, settings button and hotkey support.
- Esc only closes the mod panel without opening the game pause menu.

### Notes

- Requires BepInEx 5. Do not run alongside the original [RemoteStorage].
- Known limitations: `planetId:storageId` reuse after storage boxes are dismantled; no native rename API; inherited storage scan scope; removed pre-1.7.0 features are not restored; Locate messages may repeat the star name and auto-dismiss after about 10 seconds.
- Multiplayer/Nebula is not tested.

---

## 中文

## 1.0.1 — 2026-12-18

文档与元数据更新；核心玩法与 1.0.0 相同。

- Manifest 简短描述改为中英双语，并加入早期运钛卖点。
- README 的“为什么加入这三个功能”章节强调严格按首次打开时间排序的 Visited 列表、自定义名称和定位，并保留对应的实际游戏痛点。
- README 补充早期异星运钛的用法：在母星准备接收箱，在异星远程存入钛矿，减少往返。
- 删除所有针对 [RemoteStorage 1.7.0] 的许可证陈述，改为鸣谢其提供的灵感和 UI，并将原 mod 的提及链接到其发布页。
- `THIRD-PARTY-NOTICES.md` 更名为 `ACKNOWLEDGEMENTS.md`；旧路径保留跳转。

## 1.0.0 — 2026-12-17

首个版本。灵感来自 [RemoteStorage 1.7.0](https://thunderstore.io/c/dyson-sphere-program/p/privat_mod/RemoteStorage/)（作者 privat_mod），制作过程中有大量参考。

Visited、自定义名称和定位针对实际痛点：缓冲箱在“有 1 个物品/空”间切换时，分类列表中的条目会反复出现/消失，后面的箱子随之移位，容易点错；远程箱子多起来后找物料仓库很麻烦；起名后能分辨之后要用来取物的箱子；用来取物的箱子丢失时排查定位耗时很长。Visited 严格按首次打开时间排序，让缓冲箱位置稳定。

- **Visited / 远程访问过的**页签：首位、默认选中、严格按首次打开时间排序、空箱保留、移出访问记录不影响名称与历史；
- 自定义名称：30 个文本元素、保存/取消按钮、点击外部只失焦、取消才丢弃；
- 悬浮提示与物料历史：显示名称和当前物料名称（无数量、单空格、物品格位排序）、空箱 `（之前）` 列表、超长省略号；
- 全页签右键定位：同星球原生标记并关闭面板；异星球/太空文字提示并保持面板打开；不自动打开行星视图、不持续追踪；
- 缺失设备清理、每存档 JSON 数据库、五个更新时机；
- 保留原版储物箱/原生窗口/掉落物/设置/窗口尺寸与热键等对等行为。

已知限制：`planetId:storageId` 复用问题、无原生重命名 API、沿用原版仓储扫描范围、不恢复旧版已移除功能、定位提示可能重复星系名且约 10 秒后消失、Nebula 未测试。**不要与原版 [RemoteStorage] 同时启用。**

[RemoteStorage]: https://thunderstore.io/c/dyson-sphere-program/p/privat_mod/RemoteStorage/
[RemoteStorage 1.7.0]: https://thunderstore.io/c/dyson-sphere-program/p/privat_mod/RemoteStorage/
