# Stage 2 — 既有功能完整对等

- 日期：2026-12-17
- 状态：**阶段 2 已完成并经用户确认（进入阶段 3）**
- 分支：`develop`
- 基线：阶段 1 提交 `a6bde35`
- 目标版本：`1.0.0`

## 1. 本阶段交付

### 1.1 新增与重写模块

| 文件 | 作用 |
| --- | --- |
| `src/DropEntry.cs` | 单个地面掉落物聚合项 |
| `src/DropState.cs` | 掉落物扫描、分类、排序、拿取、全部拿取、状态消息 |
| `src/Game/TrashAccess.cs` | 读取 `TrashSystem`/`TrashContainer`、快照拿取、拾取反馈 |
| `src/Game/TrashStats.cs` | 按星球/物品/存活状态聚合与筛选掉落物 |
| `src/Game/TrashTaker.cs` | 入包、背包满掉脚下、删除已处理来源 |
| `src/Game/LiveTrashStore.cs` | 对真实 `TrashSystem` 的存取实现 |
| `src/Game/ITrashStore.cs` | 掉落物来源抽象 |
| `src/Game/TakeOutcome.cs` | 入包/掉脚下/处理堆数/跳过数 |
| `src/UI/MainWindow.cs` | 重写为完整面板：页签、掉落页、设置弹窗、拖动、缩放、关闭、状态和提示 |
| `src/UI/UiKit.cs` | 增加切角渐变窗口/按钮/格子、工具提示、状态条、行选项、自定义滚动条 |
| `src/AppState.cs` | 增加刷新循环、设置、窗口持久化、掉落物页不执行储物箱扫描、默认页签包含掉落页 |

### 1.2 功能

- 掉落物页签：
  - 始终提供“建筑掉落”和“材料掉落”两个页签；
  - 聚合所有地面掉落，按物品类型聚合，支持按物品格位或按数量排序；
  - 显示物品图标与数量；
  - 悬浮提示包含名称、类型、精确数量、沙土说明、点击全部拿取；
  - 左键单击拿取该物品的全部地面掉落；
  - 页签内“全部拿取”按钮；
  - 拿到背包、背包满掉落脚下、清理原地掉落、提示条和日志。
- 面板交互：
  - 顶部可拖动；
  - 右下角可缩放；
  - 位置和尺寸写入新 mod 配置并在重新打开/启动后恢复；
  - 右上角设置按钮和显示范围弹窗（所有星球 / 只当前星球）；
  - 设置弹窗外点击关闭并吞掉该次点击；Esc 先关闭设置弹窗、再关闭面板；
  - 关闭按钮、F9 关闭、Esc 关闭；
  - 选中储物格高亮。
- 刷新与数据：
  - 面板可见时按 `RefreshHz` 刷新（默认 60，限制 1~240）；
  - 每 0.25 秒重扫结构，缓存物品单元格，值变化时增量刷新；
  - 本地星球变化触发扫描；
  - 掉落物页开启时暂停储物箱结构扫描，仍刷新掉落物；
  - 切换设置或星球后重新扫描；
  - 隐藏时（暂停、全屏 UI）停止刷新和输入。
- 配置与补丁：
  - 保留 `ShowEmptyBoxes`：关闭后原版分类不显示空箱页签，不影响后续访问记录页签；
  - `ShowAllPlanets` 设置弹窗实时切换并写入配置；
  - 窗口位置/尺寸、ShowEmptyBoxes、ShowAllPlanets、Drops.SortByCount 在关闭时写回；
  - `KeepEnemyDrops` 可选 Harmony 前缀：启用时将黑雾地面掉落寿命设为 0；
  - 可选补丁找不到目标方法时只记警告，不阻断其它补丁。
- 双语：
  - 页签、设置弹窗、状态消息、掉落物提示、空状态提示均有中英文；
  - `Language=en` 可强制英文；`auto` 跟随游戏语言。
- 视觉：
  - 按原版色板使用切角、纵向渐变和边缘描边重写窗口、页签、格子、按钮、弹窗与提示；
  - 自定义滚动条底色、滑块与无箭头按钮；
  - 保留原版的 12 列网格、行间距、字体大小策略和右侧缩放握柄。

### 1.3 与原版功能对照

- 已实现原版 1.7.0 当前 UI 可达的功能：储物箱浏览、分类、远程打开、掉落物页、拖动/缩放、设置显示范围、刷新、窗口与设置持久化、掉落物提示与状态、双语、滚动、视觉主体和可选黑雾掉落补丁。
- 未重新实现已被旧版本移除且当前 UI 无入口的功能（搜索、分类/星球过滤、远程手持/背包搬运），与阶段 0 的用户决定一致。
- 阶段 3 以后的访问记录、名称、提示、右键与定位没有提前加入。

## 2. 游戏内验证

环境：Dyson Sphere Program 0.10.35.29659，BepInEx 5.4.23.3，Steam 启动，读取现有存档。

| 验证项 | 结果 |
| --- | --- |
| 构建 | 成功，`bin/QuickRemoteStorageBox.dll` |
| F9 打开面板 | 通过；6 个页签（建筑/原材料/混合/空箱/建筑掉落/材料掉落） |
| 显示范围切换 | 通过；只当前星球时列表数量减少，切回全部恢复；配置保存为 `ShowAllPlanets = true`（测试结束前） |
| 掉落物页 | 通过；材料掉落页读到实际地面齿轮 ×2 |
| 掉落物悬浮提示 | 通过；显示“齿轮 / 组件 · 2 个 / 点击 → 全部拿取” |
| 单击拿取 | 通过；日志“拿取掉落物 齿轮：入包 2，掉脚下 0，清理 1 件，跳过 0”，提示条显示拿取结果 |
| 全部拿取 | 通过；日志“全部拿取（材料掉落）：1 类 / 1 件地面掉落 / 入包 2 / 掉脚下 0”，提示条显示“全部拿取：1 类 · 2 个” |
| 设置弹窗 | 通过；显示范围两行和选中标记正确 |
| 设置 Esc 行为 | 通过；第一次 Esc 只关闭设置弹窗，第二次关闭面板；无游戏暂停 |
| 拖动 | 通过；配置 X/Y 由居中值更新为移动后值 |
| 缩放 | 通过；配置 W/H 由 798/580 更新为 898/633.33 |
| 位置与尺寸持久化 | 通过；F9 关闭后重开仍在拖动/缩放后的位置和尺寸 |
| 关闭按钮 | 通过；点击右上角 X 关闭面板 |
| Esc 关闭和暂停隔离 | 通过；关闭面板不触发 `GameMain.Pause()`；面板关闭后正常按 Esc 仍能打开游戏暂停菜单并恢复 |
| 原生储物箱打开 | 通过；日志 `NativeStorage: 已打开远程储物箱 #341 (storageId=12, planet=103)`，原生窗口和玩家背包打开 |
| E 关闭原生窗口 | 通过；回到正常游戏画面 |
| 英文界面 | 通过；英文页签、设置和状态显示，`Language=en` 下插件加载日志为英文 |
| ShowEmptyBoxes 过滤 | 通过；`ShowEmptyBoxes=false` 时“空箱/Empty”页签不出现 |
| 刷新 | 面板打开期间储物数量持续变化，说明刷新循环运行 |
| 设置弹窗 Repaint 警告 | 已修复；最终构建日志不再出现 `Event.Use() should not be called for events of type repaint` |

截图证据（位于工作区，不在 Git 仓库中）：

- `C:\Users\77140\.dsh\cyberpunk2077\dsp\quickrs-stage2-theme-f9.png` — 切角主题面板
- `C:\Users\77140\.dsh\cyberpunk2077\dsp\quickrs-stage2-dragged.png` — 拖动后
- `C:\Users\77140\.dsh\cyberpunk2077\dsp\quickrs-stage2-resized2.png` — 缩放后
- `C:\Users\77140\.dsh\cyberpunk2077\dsp\quickrs-stage2-reopen-persist.png` — 重开位置/尺寸保持
- `C:\Users\77140\.dsh\cyberpunk2077\dsp\quickrs-stage2-drop-tooltip.png` — 掉落物悬浮提示
- `C:\Users\77140\.dsh\cyberpunk2077\dsp\quickrs-stage2-restored-drop-tab.png` — 恢复存档后的材料掉落页
- `C:\Users\77140\.dsh\cyberpunk2077\dsp\quickrs-stage2-takeall-success.png` — 全部拿取成功与提示条
- `C:\Users\77140\.dsh\cyberpunk2077\dsp\quickrs-stage2-settings-esc.png` — Esc 关闭设置后
- `C:\Users\77140\.dsh\cyberpunk2077\dsp\quickrs-stage2-esc-close-final.png` — Esc 关闭面板后
- `C:\Users\77140\.dsh\cyberpunk2077\dsp\quickrs-stage2-native-open.png` — 最终构建远程打开原生储物箱
- `C:\Users\77140\.dsh\cyberpunk2077\dsp\quickrs-stage2-en-loaded-f9.png` — 英文界面且空箱页签被隐藏
- `C:\Users\77140\.dsh\cyberpunk2077\dsp\quickrs-stage2-en-settings.png` — 英文设置弹窗
- `C:\Users\77140\.dsh\cyberpunk2077\dsp\quickrs-stage2-en-closed-x.png` — 英文界面下点击 X 关闭后

最终构建日志中未发现来自 `Quick Remote Storage Box` 的异常或 Repaint 使用警告。测试中出现过一条其它 mod/自定义配方相关的 `Recipe Proto异常` 自动保存日志，存档仍写出，与本 mod 无关。

测试数据保护：

- 阶段 2 测试前备份：`C:\Users\77140\.dsh\cyberpunk2077\dsp\backup-20261217-201748-before-quickrs-stage2-test\`
- 测试结束后，已恢复测试前的 `Save\` 和新 mod 默认配置（`Language=auto`、`ShowEmptyBoxes=true`、窗口恢复默认，`Hotkey=F9`）。
- 测试期间产生的存档副本保留在 `C:\Users\77140\Documents\Dyson Sphere Program\Save.quickrs-stage2-posttest*`，未删除；最终阶段可清理。
- 原 [RemoteStorage] 插件及原配置仍未改动。

## 3. 测试限制与待确认

1. `KeepEnemyDrops`：
   - 已确认可选 Harmony 补丁成功挂到 `TrashSystem.AddTrashFromGroundEnemy`；
   - 测试时没有触发黑雾敌人死亡掉落的场景，所以**该开关的实际掉落寿命变化尚未在游戏中单独验证**。代码语义与 1.7.0 一致。
2. 建筑掉落页：
   - 页签已显示；测试存档中只有材料类地面掉落，没有独立验证“建筑掉落”有物品时的现场表现，使用的聚合/拿取代码与材料页相同。
3. 滚动条：
   - 自定义滚动条资源与全局样式已应用，但测试存档的分类数量没有超过当前窗口可见行数，因此未在滚动状态下截图验证。
4. 视觉：
   - 按原版色板、切角、渐变、按钮/格子样式、提示与滚动条做了重新实现，整体接近原版；不承诺逐像素一致。
5. 拖动/缩放/设置/范围切换的部分验证是在主题重写前的中段构建完成的；最终构建重测了 F9、掉落物、设置、Esc、暂停、原生打开、关闭按钮、英文和空箱过滤。之后未改动输入处理代码。

## 4. 当前待用户确认

1. 是否接受阶段 2 范围和实现；
2. 是否继续进入阶段 3（每存档 JSON 数据库与“远程访问过的”页签）；
3. 是否可以继续保留原 [RemoteStorage] 与新测试版同时安装，直到最终阶段。

2026-12-17 用户确认阶段 2 通过并同意继续阶段 3（存档数据库与“远程访问过的”页签），未要求补测清单中的遗漏项。

[RemoteStorage]: https://thunderstore.io/c/dyson-sphere-program/p/privat_mod/RemoteStorage/
[RemoteStorage 1.7.0]: https://thunderstore.io/c/dyson-sphere-program/p/privat_mod/RemoteStorage/
