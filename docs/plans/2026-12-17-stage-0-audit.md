# Stage 0 — [RemoteStorage 1.7.0] 反编译审计与 API 验证

- 日期：2026-12-17
- 修订：2026-12-18（按用户要求删除对 [RemoteStorage 1.7.0] 的许可证陈述，改为鸣谢其灵感与 UI 并链接发布页）
- 状态：**阶段 0 已完成，用户已确认（2026-12-17）**
- 基线：[RemoteStorage 1.7.0]，GUID `com.yourname.remotestorage`
- 目标 mod：Quick Remote Storage Box，GUID `top.valiantxavier.quick-remote-storage-box`，版本 `1.0.0`
- 本轮没有编写产品代码，也没有安装新 mod。

## 0. 结论摘要

1. **原版源码不可得**，但 `RemoteStorage.dll` 可以完整反编译；已用 ILSpy 11.3.0.10298 还原为 36 个 C# 文件、约 5,373 行，并进行了静态分析。
2. 当前 [RemoteStorage 1.7.0] 的用户可见功能包括：
   - F9 储物箱/掉落物选择面板；
   - 全星系或当前星球的储物箱扫描；
   - 建筑/原材料/混合/空箱分类，以及建筑掉落/材料掉落页；
   - 12 列虚拟化图标网格、图标拼合、单一物品数量、拖动、缩放、记住窗口位置/尺寸；
   - 点击储物箱格子远程打开游戏原生 `UIStorageWindow`；
   - 掉落物聚合、点击拿取、全部拿取、溢出掉脚下、沙土入沙土池、可选阻止黑雾掉落消失；
   - 设置弹出层、刷新频率、中英文、热键等配置。
3. **没有游戏原生仓储改名接口**：`StorageComponent` 无名称字段，`UIStorageWindow` 只有静态标题文本，没有改名输入/存储逻辑。因此按用户条件，自定义名称必须由新 mod 自建，不能回写游戏。
4. **原版会扫描战场分析基站**（代码中为 `BattleBaseComponent`，其 `storageId`/`storage` 属于 `FactoryStorage.storagePool`）。用户已取消独立“战场分析仪”页签；按确认，它作为原版仓储列表中的设备保留，并适用通用的访问记录、名称、悬浮提示和定位功能。
5. **目标“目的地标记” API 已确认**：原版行星视图右键路径为 `UIGlobemap.LocateLogic()` → `UIGlobemap.SetLocationTracking(astroId, localPos, detailId)`。该方法会通过 `WarningSystem.NewWarningData(-6, 0, 519)` 建立位置跟踪标记，并先清除旧的位置跟踪。新 mod 可直接调用此方法，不需要自己绘制“目的地”。
6. **储物箱的原始 ID 不是跨拆除/重建稳定的唯一 ID**：
   - `FactoryStorage.storagePool` 的 `storageId` 会从回收池复用；
   - `PlanetFactory.entityRecycle` 也会复用 `entityId`。
   - 原版界面用的键是 `planetId:storageId`。**用户最终选择使用原版仓储身份 `planetId:storageId`（原 `StorageInfo.Key`）作为数据库键，不添加 entityId/位置/朝向，并接受 storageId 复用导致旧元数据跟随新箱子的已知限制。**
7. **原本地用户不使用的功能代码仍留在反编译结果中**（远程搬运/手持、搜索、分类/星球过滤等）。CHANGELOG 说明这些 UI 在 1.2.0/1.3.0 已被移除，当前 UI 没有入口；**用户已确认不重新实现这些旧功能，以当前 1.7.0 用户可见功能为对等范围。**
8. **名称输入用新 mod 自绘 UI 可实现**。须自己维护输入框焦点、草稿和“关闭名称界面”的行为；Unity IME 支持中文输入；键盘被聚焦时还要把 `VFInput.inputing` 设为 true，避免 WASD/快捷键/F9 穿透。**用户已确认名称界面提供明确的“保存”和“取消”按钮。**细节见第 6 节。
9. 没有发现阻塞后续阶段的技术问题；用户已确认阶段 0 的全部取舍（详见第 10 节），可以进入阶段 1。

## 1. 基线与工具

### 1.1 原版二进制

- 安装了以下插件：
  - 路径：`E:\Games\SteamGames\steamapps\common\Dyson Sphere Program\BepInEx\plugins\RemoteStorage\RemoteStorage.dll`
  - 大小：73,728 字节
  - 版本：1.7.0
  - GUID：`com.yourname.remotestorage`
  - SHA-256：`57A71C7E7B2C7A0AA1CE74AF1229328E29269DD3B2851993C8B89B3DE28AD580`
- 原包位置：`C:\Users\77140\.dsh\cyberpunk2077\dsp\RemoteStorage-pkg`；包内没有源码、PDB、csproj、sln。
- 原 README 与 CHANGELOG 已研读；它们列出 1.7.0 的公开功能与历史变更。
- 感谢 privat_mod 的 [RemoteStorage 1.7.0] 提供的灵感和 UI；本项目在制作过程中对其有大量参考，并链接其 Thunderstore 发布页。

### 1.2 反编译工具与产物

- 反编译工具：ILSpy command line 11.3.0.10298（ICSharpCode.Decompiler 11.3.0.10298），在 `C:\Users\77140\.dsh\cyberpunk2077\dsp\tools\ilspycmd\` 下（工作区工具，不会提交到新仓库）。
- 完整反编译产物（工作区，不会提交到新仓库）：
  - `C:\Users\77140\.dsh\cyberpunk2077\dsp\RemoteStorage-1.7.0-decompiled\`
  - 36 个 C# 文件，约 5,373 行，含 `RemoteStorage.csproj`（仅作为元数据参考，不是原项目工程）。
- 相关游戏 API 反编译缓存：`C:\Users\77140\.dsh\cyberpunk2077\dsp\game-api-decompiled\`。
- 部分 ILSpy 输出为 UTF-16LE，分析时已转换为 UTF-8；读取时出现的个别 `Unknown result type` 注释来自缺少程序集引用，不影响方法结构判断。
- 反编译源不能视为“原版源码”；新项目仍按行为规格从零编写。

### 1.3 目标运行环境（已存在）

- 游戏：Dyson Sphere Program `0.10.35.29659`。
- BepInEx：5.4.23.3。
- 原配置：`BepInEx\config\com.yourname.remotestorage.cfg`。
- 原配置当前：
  - `General.Hotkey = Alpha1 + LeftAlt`（物理 LeftAlt + 1）；
  - `Language = zh`；
  - `RefreshHz = 60`；
  - `ShowEmptyBoxes = true`；
  - `ShowAllPlanets = true`；
  - 其余按默认值；
  - Window 配置存在（用户未修改）。
- 目标仓库：`C:\Users\77140\.dsh\cyberpunk2077\dsp-quick-remote-storage-box`；远程 `git@github.com:XSun771/dsp-quick-remote-storage-box.git`。
- 阶段 0 开始时新仓库尚无 Git；本审计与需求文档作为仓库的首批文档纳入版本管理。

## 2. [RemoteStorage 1.7.0] 功能清单

以下均为当前 UI 实际可达、且需要在新 mod 中重写的既有功能。

### 2.1 面板和窗口

- 通过 BepInEx `KeyboardShortcut.IsDown()` 切换面板；默认 F9。
- 面板是 IMGUI 绘制，不是 uGUI。
- 窗口可拖动、可从右下角缩放；宽高保存到配置。
- 窗口位置和尺寸有最小/最大限制，随屏幕尺寸自适应并限制在屏幕内：
  - 12 列，格子随宽度缩放；
  - 最小窗口宽 510、高 320；最大宽为 1518 或屏幕宽；格子范围 36–120 px；
  - 窗口高度决定可见行数，超出滚动。
- 首次打开未配置位置时居中。
- 窗口缩放系数由屏幕高度/1080 限制在 0.75–1.5。
- 游戏暂停或打开全屏 GUI（例如物品选择器）时，面板隐藏；取消隐藏后恢复显示，面板保持打开状态。
- 有设置按钮和关闭按钮；点击设置按钮打开显示范围弹出层。
- 设置弹出层含：
  - 显示所有星球的储物箱、凋落物（默认）；
  - 只显示当前星球的储物箱、凋落物。
- 关闭方式：
  - 再次按 F9；
  - 点击 ×；
  - 按 Esc（如果设置弹出层打开，先关闭弹出层）；
  - 点击储物箱格子打开原版窗口时自动关闭面板。
- 游戏数据/玩家不存在时自动关闭面板。
- 面板在游戏暂停/全屏界面隐藏期间不刷新；回到可见后继续刷新。
- 打开设置弹出层时，点弹出层外部会关闭弹出层并消耗该次点击（约 250ms 防穿透）。
- 提示/状态文字：掉落物操作结果在底部短暂显示（默认 4 秒，部分 6 秒）。
- 面板样式：深色半透明切角窗口、青色描边、物品格切角、图标网格、滚动条样式、中英字体选择。
- 鼠标位于面板上时，阻止点击/拖动穿透到游戏世界（修改 `VFInput.onGUI`/`onGUIOperate` 并配合输入补丁）。

### 2.2 页签

- 现有储物箱分类页签：
  - 建筑（0）
  - 原材料（1）
  - 混合（2）
  - 空箱（3）：仅当存在空箱时出现
- 现有掉落物页签：
  - 建筑掉落（10）
  - 材料掉落（11）
- 原始默认选中逻辑 `AppState.PickDefaultTab()`：选择箱数最多的分类；若没有箱子，选择有掉落物的页；否则第一页。
- 页签在窗口顶部，按钮尺寸随页签数量自适应；页签字体 9/10/11 随页签宽度变化。
- 在掉落物页签时，页签行右侧有“全部拿取”按钮。
- 切换页签会重置该页滚动并标记刷新。
- **新需求覆盖**：新 mod 的“远程访问过的”/`Visited` 固定为第一页签，且每次打开面板都默认选中它；不保留原版“选最多箱子分类”的默认行为。

### 2.3 储物箱扫描、分类和展示

- 扫描 `GameMain.data.factories` 中每个已存在工厂的 `factoryStorage.storagePool`。
- 只保留：
  - `storagePool[i] != null && id == i`；
  - 有有效 `entityId`，且 `entityPool[entityId].id == entityId`。
- 每个有效储物组件的身份键：`planetId + ":" + storageId`。
- 记录 `PlanetId / StorageId / EntityId / ProtoId / Planet / Star / Storage / BuildingName`。
- `BuildingName` 来自实体 `protoId` 对应的物品名。
- 扫描覆盖范围：
  - 显示范围 = 全部星球时：全部工厂；
  - 显示范围 = 当前星球时：只扫描 `GameMain.localPlanet.id` 的工厂（但新 DB 需求要求全量验证，见第 7 节）。
- README 明确：储物箱、配送器等带 `StorageComponent` 的实体在内；物流塔/储液罐库存不在范围内。
- 新发现：`BattleBaseComponent`（战场分析基站）也拥有 `storageId` 和 `storage`，因此原版扫描器会包含它；原版并无专门的战场分析仪页签。
- 配置 `ShowEmptyBoxes = false` 时，扫描依然读空箱，但在过滤阶段隐藏空箱；空箱页签也会因无空箱而不出现。
- 按星球分组（`PlanetGroup`），当前星球组优先，组按星系索引、轨道索引、星球 ID 排序；组内储物箱按 `EntityId` 排序。
- `StorageInfo.Refresh()` 对储物箱内容的处理：
  - 聚合 `grids` 中每个 `itemId > 0 && count > 0` 的堆叠；
  - 汇总 `TotalCount`、`UsedSlots`、`DistinctCount`；
  - 自己维护物品列表；按物品类别和 `itemId` 排序（**不是**按 `GridIndex`）；
  - 维护按数量排序的前四种物品 `TopItems`；
  - 分类：
    - 空箱：无物品 → CatEmpty；
    - 单一物品：按 `ItemDb.IsBuilding` 分为 CatBuilding/CatMaterial；显示数量；按该物品 `GridOrder` 排序；
    - 多个物品：CatMixed；不显示数量；按数量最多的物品的 `GridOrder` 排序。
  - 每个分类列表再按 `SortOrder`、星球 ID、实体 ID 排序。
- 数量格式 `Locale.Compact`：
  - 中文：<10000 原数字；≥10000 使用 `W`（万）；≥100000000 使用 `亿`；
  - 英文：<10000 原数字；≥1000 使用 `K`；≥1000000 使用 `M`；
  - 均保留 10 倍精度的一位小数，最大位数截断。
- 图标：
  - 单一物品种类：该物品图标；
  - 多种物品：最多四种图标拼合；
  - 空箱：储物箱/建筑图标；
  - 物品表通过 `LDB.items` 查找；未知物品有回退 `?` 等处理（见 `UiKit`）。
- 每个分类列表支持滚动；不存在的虚拟格也绘制空槽。
- 选中项（`Selected`）有角括号高亮；原版点击打开时设置，但随后关闭面板。

**与新需求相关的重要差异**：
- 原版 `StorageInfo.Items` 的物品顺序是“物品类别 + ItemId”，不是用户要求的“游戏物品选择器顺序”。新 mod 的悬浮提示必须单独按 `ItemProto.GridIndex` 排序。
- 原版没有储物箱悬浮提示；1.3.0 CHANGELOG 明确“不再有悬停文字/ShowTooltips 移除”。新需求会重新加入一个专用的储物箱提示，不恢复旧 1.2.0 的全功能悬浮详情。
- 原版没有右键菜单。

### 2.4 远程打开储物箱（原生窗口）

原版流程（`NativeStorage`）：

- 左键点击储物箱格子 → `NativeStorage.TryOpen(box)`。
- 打开时：
  - 临时清除 `VFInput.escape`/`delayedEscape`；
  - 清空当前观察目标（`InspectNothing()`）；
  - 强制关闭已有 `UIStorageWindow`、清零其 `_storageId`；
  - 关闭其它功能窗口、打开玩家背包；
  - 用 Prefix 拦截 `UIStorageWindow._OnOpen`，在补丁中直接设置：
    - `window.factory = 目标工厂`
    - `window.factoryStorage = 目标工厂的 factoryStorage`
    - `window.player = GameMain.mainPlayer`
    - `window.history = GameMain.history`
    - `window.storageId = 目标 storageId`
    - 将窗口置顶；
  - 若原生窗口没有激活，会再尝试直接 `_Open()`。
- 远程会话期间：
  - 重绑 `UIStorageWindow._OnUpdate` 前的 `factory/factoryStorage/storageId`，防止游戏重新绑定到本地工箱；
  - 屏蔽 `UIGame.OnPlayerInspecteeChange` 对储物箱窗口的改写；
  - 在 `UIGame._OnUpdate` 前清空 Escape；
  - 关闭时清理会话。
- 因此原生取放、拆分、排序、过滤、输入限制都由游戏原版逻辑完成，模组不自己搬运/复制物品。
- 打开成功后原版面板自动关闭。
- 箱子被拆除或数据失效时，原生窗口按游戏原有行为关闭。
- 打开原生窗口时同时打开玩家背包。

需要保留的 Harmony 补丁位置（原版）：
- `VFInput.UpdateGameStates` Postfix；
- `UIGame.OnPlayerInspecteeChange` Prefix；
- `UIStorageWindow._OnUpdate` Prefix；
- `UIStorageWindow._OnClose` Postfix/Finalizer；
- `UIStorageWindow._OnOpen` Prefix；
- `UIGame._OnUpdate` Prefix；
- `TrashSystem.AddTrashFromGroundEnemy` Prefix（可选、非必需）。

**新需求新增挂钩点**：
- 成功打开储物箱时记录首次访问并更新该箱缓存；
- 通过本 mod 打开的原生窗口关闭时，再查询/更新该箱并写入数据库；
- 失败打开不记录访问。

### 2.5 掉落物功能

- 数据来源是 `GameMain.data.trashSystem.container` 的 `TrashObject`/`TrashData`。
- 只统计：
  - `TrashObject.item > 0`，`count > 0`，`expire < 0`；
  - 显示范围 = 当前星球时，`TrashData.landPlanetId > 0 ? landPlanetId : nearPlanetId` 必须等于当前星球 ID。
- 按物品类型汇总，分为建筑掉落/材料掉落；按 `ItemDb.IsBuilding` 分类。
- 排序：默认按 `ItemProto.GridIndex`；配置 `Drops.SortByCount = true` 时按数量降序，数量相同回落到格位排序。
- 点击掉落物格子：拿取该物品在当前范围内全部地面掉落；右键拿取？原版代码只对左键点击响应；右键没有拿取逻辑。
- 全部拿取：当前掉落物页签的所有物品一次拿取。
- 拿取流程：
  - 将每个地面堆叠先尝试 `TryAddItemToPackage`；
  - 装不下的余量按游戏原版行为掉在玩家脚下；
  - 无论是否入包，都会删除原地面堆叠（溢出被重新生成在脚下）；
  - 单次最多处理 20,000 个地面堆叠；
  - 沙土物品 1099 走沙土池逻辑；
  - 拿取后调用游戏通知、UIItemup 音效/特效（部分情况下）。
- 拿取结果在面板底部显示，包含：拿取种类/数量、入包数、掉脚下余量、背包满等。
- 掉落物扫描随刷新频率执行；储物箱内容也按 `RefreshHz` 刷新，结构扫描每 0.25 秒。
- 配置 `Drops.KeepEnemyDrops` 开启时，对 `TrashSystem.AddTrashFromGroundEnemy` 打补丁，将生命设为 0（仍受 trashCount < 20000 限制），让黑雾掉落不自动消失。默认 false。
- 停止在掉落物页时暂停储物箱扫描；切回箱子页强制刷新。

### 2.6 刷新和性能行为

- `AppState.TickRefresh()`：
  - 取 `RefreshHz`（1–240，默认 60）；
  - 按频率限制扫描/刷新；
  - 不是掉落物页签时：
    - `RefreshDirty`、距上次结构扫描 ≥0.25 秒、或当前星球变化时，重新 `Scan(false)`（扫描储物箱结构并读取内容）；
    - 否则只 `RefreshValues()`（复用 StorageInfo、更新内容，不重建分组）；
    - 结构扫描后 `RebuildFiltered`；
  - 每帧都 `Drops.Scan`（每秒按刷新频率）。
- 面板打开时 `Scan(true)` 会重新扫描结构并刷新；`Drops.Scan`。
- 本地星球改变时迫使结构重扫。
- 面板不可见（暂停/全屏 UI）时不刷新。
- 进入掉落物页会暂停储物箱扫描；切回时自动重扫。
- 配置 `ShowAllPlanets` 同时影响储物箱扫描、掉落物扫描、掉落物拿取范围。
- **新需求**要求 DB 的“上次非空列表”不被 UI 自动刷新更新；同时新增在打开/关闭面板时全量扫描更新 DB。原版刷新机制仍保留用于 UI 显示。

### 2.7 配置

原配置项（新 mod 使用相同键名和默认值，但使用新 GUID 的独立配置文件）：

| 配置项 | 默认值 | 约束/说明 |
| --- | --- | --- |
| `General.Hotkey` | `F9` | KeyboardShortcut |
| `General.Language` | `auto` | `auto` / `zh` / `en` |
| `General.RefreshHz` | `60` | 1–240 |
| `General.ShowEmptyBoxes` | `true` | 是否显示空箱 |
| `General.ShowAllPlanets` | `true` | 全部星球/当前星球范围 |
| `Drops.SortByCount` | `false` | 掉落物按数量排序 |
| `Drops.KeepEnemyDrops` | `false` | 保住黑雾掉落 |
| `Window.X` / `Window.Y` | `-1` | 自动居中 |
| `Window.W` / `Window.H` | `798` / `580` | 1080p 基准，可缩放并记忆 |

- 语言 auto 解析：中文游戏语言时中文，否则英文；用户当前本地是 `zh`。
- 旧 mod 的这一份本地配置中，除热键外用户未改动；新 mod 本地安装只需覆盖热键为等效 `Alpha1 + LeftAlt`，其余使用默认值。
- **新 mod 的配置路径预计**为 `BepInEx\config\top.valiantxavier.quick-remote-storage-box.cfg`。
- 新 mod 使用独立 GUID，不会自动读取旧 cfg（旧 mod 最终卸载）。

### 2.8 已移除/未暴露的遗留代码

以下代码仍在 1.7.0 反编译结果中，但当前 UI 没有入口，CHANGELOG 也说明它们已在历史版本中被移除/替换。**建议不列为 1.7.0 用户可见功能，不复制到新 mod**：

- 远程拿起/放下（`PickFrom*`, `DropInto*`, `CarryState`, `CarryReservation`, `RemoteTransfer` 等）；
- 背包界面（`InventoryScroll`, `Package*` 等）；
- 搜索（`Search`, `SearchFocused`, `MatchesBoxName`, `ItemDb.Matches` 等）；
- 星球筛选/物品类别按钮（`PlanetFilter`, `CategoryFilter` 等）；
- 旧的“ShowEmptyBoxes 开关/星球侧栏”等 UI 控件；
- 1.1.0/1.2.0 时代的文字详情提示。

历史证据：
- CHANGELOG 1.1.0：拿起/放下、背包面板、搜索/分类过滤等；
- CHANGELOG 1.2.0：逻辑改为“只做选择器，点击后打开原生窗口”，不再自行搬运物品；
- CHANGELOG 1.3.0：明确移除搜索框、星球侧栏、空箱开关、物品类型分类按钮等，界面改为纯图标方格；
- 当前 `MainWindow` 仅调用 `OpenBox`，没有调用任何 `PickFrom*` / `DropInto*` / `RemoteTransfer`。

待用户确认：是否按“当前 1.7.0 可见功能”为对等范围（不复活上述旧功能）。

## 3. 目标新功能的技术整合点

### 3.1 第一页签和默认选择

- 保持原版页签系统，但插入“远程访问过的”/`Visited` 为固定首项。
- 每次 `OpenPanel` 完成后强制选择首个页签。
- 面板保持打开期间的自动/手动结构重扫不应该把用户强制拉回首项；只在“面板打开”事件设置默认页签。
- 访问记录列表需要单独的排序（首次访问时间升序），与现有分类的 `SortOrder` 分开。
- 新建/移出访问记录后，更新页签数据但不改变当前选中页签（除非原版刷新逻辑本来会重选）。

### 3.2 名称、提示和上次物料列表

- 原生名称不可用；自定义名称存 DB。
- 悬浮提示使用 mod 自绘 IMGUI 提示样式，不写入游戏原生窗口。
- 当前物料名称列表必须按 `ItemProto.GridIndex` 排序；不受 `StorageInfo.Items` 原排序影响。
- 上次非空列表按设备记录完整物品 ID 数组；显示时按当前语言和当前物品格位排序生成名称。
- 前 30 字符截断规则见需求文档第 5.6 节；前缀/省略号不计入。
- 显示空箱提示时读取缓存；若当前箱非空，提示显示当前列表并更新缓存；无历史时物料行留空/不显示。
- 所有页签中显示的设备通用；战场分析基站也适用。
- 需要把“储物箱悬浮提示”与原有“掉落物悬停提示”共存：同一抽屉/单元格事件不能互相干扰。
- 如果用户没有设置任何名称且当前没有历史非空列表，两个内容行都为空；建议不显示空白提示框（实现细节待阶段 4 验收）。

### 3.3 右键菜单、重命名 UI

- 当前面板只有左键语义；右键菜单和重命名输入是新 UI。
- 右键菜单应只对设备格子有效，应吞掉右键事件，避免触发游戏原生物品拆分等行为。
- 菜单项：重命名、定位、移出访问记录（仅访问记录页）。
- 重命名 UI 采用 mod 自绘输入框：稳定焦点状态、草稿状态、保存/取消状态；不依赖游戏 `UIStorageWindow`。
- 用户确认的失焦/关闭语义：
  - 点击输入框外部只失焦；文本仍在，可重新聚焦；不提交、不关闭名称界面；
  - 关闭名称界面（Enter、Esc、关闭面板等，除“取消”外）提交当前文本；
  - “取消”按钮关闭并丢弃文本；
  - 空文本允许保存为空名。
- 在输入框获得焦点时需要阻断游戏键盘输入（见第 8.3 节）。
- 名称只在提交时写入 DB；失焦不写。

### 3.4 定位

- 仅当玩家位于目标星球（`GameMain.localPlanet != null && GameMain.localPlanet.id == box.PlanetId`）时调用：
  - `UIRoot.instance.uiGame.globemap.SetLocationTracking(planetId, localPos, detailId)`；
  - 之后关闭本 mod 面板。
- 不同星球或玩家在太空：只显示提示，不调用标记 API，不自动跳转/打开星图；面板保持打开以便阅读提示；文字必须包含星系名和星球名。
- 目标已不存在：显示提示、清除记录、不标记；面板保持打开（建议）。
- 标记 API 内部会清除旧的位置跟踪并设置新的位置跟踪；新 mod 不维护自己的标记状态，也不做持续追踪。
- 目标位置/图标：应尽量模拟行星视图中右键该建筑的行为：
  - `localPos` 使用实体位置换算到地表（与 `LocateLogic` 对实体目标的处理一致）；
  - `detailId` 传建筑 protoId，让标记使用目标建筑图标；
  - 具体数值和阶段 5 实测结果记录在阶段 5 报告。
- 参考实现位置：
  - `Assembly-CSharp` 的 `UIGlobemap.LocateLogic`（右键处理）；
  - `UIGlobemap.SetLocationTracking`；
  - `WarningSystem.NewWarningData/RemoveAllLocationTracking`；
  - `WarningData.LOCATION_TRACKING = -6`，`LOCATION_SIGNALID = 519`；
  - `UIGame.globemap` 是 public 字段。
- 是否打开“行星视图”（`UIGame.OpenGlobemap`）不是用户要求，新 mod 暂不自动打开；只设置标记。若阶段 5 实测发现不打开视图时标记不可见，将作为实现问题再处理。

### 3.5 无后台、全量扫描和数据清理

- 原版 UI 自动刷新仅在面板可见时运行；DB 更新不使用这个刷新。
- 新 DB 使用独立的更新路径：
  - 打开面板：加载当前存档 DB，执行全量（所有已扫描工厂/星球）内容收集，更新每条记录的 `lastNonEmptyItemIds`，清理确认缺失的记录，然后写盘。
  - 关闭面板：同样全量扫描/更新/清理/写盘；若游戏数据/玩家不存在（退出、返回菜单）则不扫描不清理。
  - 悬浮、mod 打开、原生窗口关闭：只更新目标设备，并写盘。
  - 名称提交、移出访问记录：只写相关元数据。
- UI 显示范围（全部星球/当前星球）不影响数据库完整性检查；UI 仍按范围过滤。原版 README 明确：游戏卸载星球的显示不卸载工厂数据，数据仍在内存中，因此全量扫描理论上覆盖所有已建造星球。
- 清理必须避免误删：
  - 只有扫描明确成功、且该仓储身份找不到时，才从 DB 删除；
  - 若游戏/存档尚未加载、扫描发生异常或工厂数据不完整，不清理；
  - 显示范围过滤不构成删除依据；
  - 不把单次查询失败等同于设备不存在。
- 新 mod 不读取旧 [RemoteStorage] 配置；没有旧 DB 迁移。
- 退出游戏不扫描、不更新、不写盘；所有触发点立即落盘，不依赖退出写盘。
- 全量扫描同时用于更新“上次非空列表”，可能比原版在当前星球模式下更重；这是用户确认的行为，需要在实现中保证仅在open/close两个事件执行，不增加定时全扫。

## 4. 游戏数据与 API 对照表

| 用途 | API / 字段 | 状态 |
| --- | --- | --- |
| 读取工厂列表 | `GameMain.data.factories`、`factoryCount` | 已验证于原版扫描器 |
| 读取仓储池 | `PlanetFactory.factoryStorage.storagePool`、`storageCursor` | 已验证 |
| 仓储ID | `StorageComponent.id`、`FactoryStorage.NewStorageComponent`/`RemoveStorageComponent` | 已验证；会被回收 |
| 实体身份 | `StorageComponent.entityId`、`PlanetFactory.entityPool[entityId]` | 已验证；entityId 也会回收 |
| 实体位置/proto | `EntityData.pos`、`protoId` | 已验证字段存在 |
| 物品信息 | `LDB.items.Select(itemId)`、`ItemProto.name`、`GridIndex` | 原版 `ItemDb` 已验证 |
| 本地星球 | `GameMain.localPlanet`、`PlanetData.id`/`astroId` | 已验证；`PlanetData.astroId == id` |
| 当前存档名 | `GameMain.data.gameName` | 旧工程已验证（StationLogicRules） |
| 原生窗口 | `UIStorageWindow` 及其 `_OnOpen`/`_OnUpdate`/`_OnClose` | 原版补丁已验证 |
| 原生打开入口 | `UIRoot.instance.uiGame`、`OpenStorageWindow()`、`OpenPlayerInventory()`、`ShutAllFunctionWindow()` | 原版已验证 |
| 跳过观察改写 | `UIGame.OnPlayerInspecteeChange` | 原版补丁已验证 |
| 掉落物池 | `GameMain.data.trashSystem.container` 的 `trashObjPool`/`trashDataPool`/`trashCursor` | 原版已验证 |
| 掉落物拿取 | `TrashSystem.RemoveTrash`、`Player.TryAddItemToPackage` | 原版已验证 |
| 目标标记 | `UIRoot.instance.uiGame.globemap.SetLocationTracking(astroId, localPos, detailId)` | 已验证路径与代码 |
| 位置标记底层 | `WarningSystem.NewWarningData(-6, 0, 519)`、`RemoveAllLocationTracking()` | 已验证 |
| 仓储原生名称 | 无 | 已验证不存在 |
| 游戏 InputField IME | Unity IME 支持；`VFInput.inputing` 由选中 InputField 决定 | 设计可用；需游戏内实测 |

## 5. 稳定仓库身份分析（已确认）

### 5.1 问题

原版 UI 的 `StorageInfo.Key = planetId + ":" + storageId` 与 `StorageComponent` 的 `id` 都是储物池槽位。游戏回收机制导致：

- 拆掉一个箱子后，`FactoryStorage.RemoveStorageComponent` 会把该 `storageId` 放进 `storageRecycle` 栈；
- 新建箱子时 `NewStorageComponent` 优先复用该 ID；
- 实体 `entityId` 同样从 `PlanetFactory.entityRecycle` 复用；
- 若用户在同一位置立即重建相同类型的箱子，可能得到相同的 `planetId + storageId + entityId + protoId + 位置`，此时从现有数据无法区分旧箱子与新箱子。

### 5.2 用户确认结果（2026-12-17）

用户决定：**数据库使用原版 [RemoteStorage] 的仓储身份**，即原版 `StorageInfo.Key = planetId:storageId`，不添加 entityId、protoId、位置、朝向等复合字段，保持简单。

说明：由于 `storageId` 只在单个星球的 `FactoryStorage` 内唯一，原版键以及新 DB 键包含 `planetId`，以免不同星球的相同 storageId 冲突。这属于原版仓储身份，不增加额外设备指纹。

### 5.3 接受的风险

- 如果储物箱被拆除后，新箱子复用了同一个 `storageId`，旧名字、访问记录和“上次物料列表”会被当作同一个设备保留（或在下一次全量扫描时若没有相同键被删除）。用户已确认接受该限制。
- 审计阶段原先建议的 entityId/位置/朝向复合键**不会实现**；v1.0.0 保持简单。
- 删除设备记录时按 `planetId:storageId` 删除整条记录；具体 JSON 结构见第 7 节。

## 6. 名称输入 UI 的具体可行性

### 6.1 无原生能力

- `StorageComponent` 字段仅有 proto/part/vehicle/id/entityId/链/类型/尺寸/格子等，无名称字段。
- `UIStorageWindow` 字段包含 `titleText`，但没有名称输入控件、名称存储字段或改名方法；标题由游戏根据建筑显示。
- 因此按用户条件，名称由新 mod 保存/显示，完全不写回游戏原生储物通道。

### 6.2 实现方式

- 新 mod 仍用 IMGUI 绘制主面板；重命名 UI 建议也用 IMGUI 自绘输入框，避免在 IMGUI 上叠加 uGUI 输入框的层级/输入焦点问题。
- 需要维护独立状态：
  - 当前名称编辑对象（原版仓储键 `planetId:storageId`）；
  - 已保存值、草稿值；
  - 输入框是否获得焦点；
  - 名称界面/重命名控件是否打开；
  - 是否取消本次输入。
- 标准 IMGUI 控件自身会在点击别处时失焦；用 `GUI.SetNextControlName`、`GUI.GetNameOfFocusedControl`、`GUI.FocusControl` 管理。但“失焦不提交/不关闭”必须由自建状态保证，不能使用默认的 onEndEdit 即保存逻辑。
- 名称界面提供明确的“保存”和“取消”按钮。
- Enter（且不在 IME 组合输入中）提交并关闭；Esc 提交并关闭；“保存”按钮提交并关闭；点击名称界面外的普通界面只失焦；关闭名称界面（非取消）提交；“取消”按钮丢弃并关闭；关闭整个面板时提交（游戏退出/返回主菜单不算正常关闭，按第 7 节不写盘）。
- 输入框最长 30 个字符（按 Unicode 文本元素计，中文/英文/数字/空格/标点均 1）；在 IME 组合输入、粘贴时同样截断/拒绝超出部分。
- 如果输入框中文字正在 IME 组合，Enter 通常应首先提交候选词而不是保存名称；实现时需检查 `Input.compositionString` 或等价状态，具体行为在阶段 4 实测。

### 6.3 键盘穿透

- 面板已通过 `VFInput.onGUI` 等机制阻止鼠标穿透。
- 但 `VFInput.inputing` 默认只有在选中 uGUI `InputField` 时才为 true；IMGUI 输入框不会自动设置它。若聚焦命名输入框，WASD/快捷键/F9 可能被游戏接收。
- 必须在名称输入框聚焦时让 `VFInput.inputing` 为 true（例如扩展原有 `VFInput.UpdateGameStates` Postfix，设置该标志），并在失焦后恢复；同时保留对 `VFInput.escape` 的处理，确保 Esc 先由名称界面处理。
- 输入框失焦（点击其它地方）后应恢复游戏输入；名称界面仍保持打开。
- 输入框获得/失去焦点时不得自动提交，只更新自建状态。

### 6.4 状态机（待阶段 4 实现与验证）

| 操作/状态 | 文本草稿 | 名称界面 | 是否保存名称 |
| --- | --- | --- | --- |
| 右键“重命名” | 预填已保存名称 | 打开，输入框聚焦 | 否 |
| 在输入框外部普通界面点击 | 保留 | 保持打开、输入框失焦 | 否 |
| 再次点击输入框 | 保留 | 保持打开、输入框重新聚焦 | 否 |
| Enter / Esc / “保存”按钮 | 当前文本 | 关闭 | 是 |
| 关闭名称界面控件 / 关闭 mod 面板 | 当前文本 | 关闭 | 是 |
| 点击“取消”按钮 | 丢弃 | 关闭 | 否 |
| 游戏进程退出/返回主菜单 | 未提交草稿不保存 | 随进程结束 | 否（按退出不写盘要求，用户已确认） |

## 7. 建议的数据库设计与更新流程

### 7.1 文件

- 每个存档一个 JSON 文件：
  - `BepInEx\config\top.valiantxavier.quick-remote-storage-box\saves\<sanitizedSaveName>.json`
- 存档名来源：`GameMain.data.gameName`。名称清理、非法字符处理采用安全文件名；如果读不到存档名/数据不完整，不加载、不写盘。
- 使用游戏自带的 `Newtonsoft.Json.dll`（已在 `DSPGAME_Data\Managed` 找到）。
- 原子写入（临时文件 + 替换）并保留有效文件；整体写入只在明确触发点执行。

### 7.2 数据形式

```json
{
  "schemaVersion": 1,
  "saveName": "20261215",
  "devices": {
    "<planetId>:<storageId>": {
      "customName": "",
      "firstAccessUtc": "2026-12-17T11:00:00.0000000Z",
      "lastNonEmptyItemIds": [1001, 1120]
    }
  }
}
```

- `customName`: 空字符串允许；最长 30 个文本字符。
- `firstAccessUtc`: 仅在通过本 mod 成功打开时设置；移出访问记录时移除该字段（或置空）；重新加入时取新时间。按升序排列“远程访问过的”。
- `lastNonEmptyItemIds`: 完整物品 ID 数组；为空表示无任何非空快照。当前非空时更新；当前为空时保留旧数组。
- 只有具备名称、访问记录或非空物料的设备才需要持久记录；没有信息的空箱不写入。
- 无数量、无物品显示名字符串（名字动态按语言生成）。
- 清空名称只会让 `customName` 为空；移出访问记录只清 `firstAccessUtc`；名字/历史列表不被清除，直到缺失清理或用户删除相关数据。当前版本没有“删除设备记录”的单独 UI。

### 7.3 更新触发表

| 时机 | 全量/目标 | 数据动作 | 写盘 |
| --- | --- | --- | --- |
| 面板打开（`OpenPanel`） | 全量（所有星球工厂） | 加载存档 DB；读所有储物当前内容；对每个非空更新 `lastNonEmptyItemIds`；清理确认缺失记录；UI 过滤 | 是 |
| 面板关闭（正常关闭：F9/Esc/X/打开储物箱后的自动关闭） | 全量（所有星球工厂） | 与打开相同；若游戏数据/玩家不存在则不扫描不写 | 是 |
| 鼠标进入一个储物箱格（每次进入新目标） | 目标 | 读当前内容；非空更新缓存；提示当前或历史内容 | 是（每次目标切换） |
| 通过本 mod 打开储物箱成功 | 目标 | 记录/保留 `firstAccessUtc`；读当前内容；更新缓存 | 是 |
| 通过本 mod 打开的原生储物箱窗口关闭 | 目标 | 再读当前内容；更新缓存 | 是 |
| 提交重命名 | 目标 | 更新 `customName` | 是 |
| 移出访问记录 | 目标 | 清除 `firstAccessUtc` | 是 |
| UI 自动刷新（60Hz 等） | 全部显示对象 | 不更新 DB | 否 |
| 退出游戏 | 无 | 不扫描、不更新、不写盘 | 否 |
| 后台/离线 | 无 | 不扫描 | 否 |

用户已确认：鼠标持续悬浮时，只在“进入一个新格子”时更新 DB；提示内容仍可依据当前数据刷新，但不逐帧写盘。不需要在持续悬停期间额外写入缓存（除非通过其它已确认触发点如打开/关闭面板）。

### 7.4 缺失清理

- 仅在一个成功、完整的全量扫描后，用当前原版仓储键集合（`planetId:storageId`）比对 DB；找不到的键整条删除。
- 单设备查询失败/临时取不到 `StorageComponent` 不直接删除。
- 因当前范围过滤而不可见的设备不删除（DB 用所有星球扫描）。
- 存档加载中、离开存档、切换存档、扫描异常时不删除。
- 用户要求“硬删除对应记录”；没有回收站/恢复功能。

### 7.5 与显示范围的关系

- DB 使用全量扫描；UI 的分类和“Visited”列表都按 `ShowAllPlanets`/当前星球过滤。
- `ShowAllPlanets` 不影响访问记录/名称/缓存的持久数据。
- 用户已确认：`ShowEmptyBoxes = false` **不隐藏“远程访问过的”页签中的空箱**；访问记录页签始终显示所有已访问设备。该配置只影响原分类页签。

## 8. 物品列表、命名与字符计数实现口径

1. 当前内容：遍历 `StorageComponent.grids`，聚合 `itemId > 0 && count > 0` 的唯一种类；不显示数量。
2. 排序：本新功能按 `ItemProto.GridIndex` 升序；无效/无格位的 ID 排最后并保持稳定顺序（同序按 itemId）。
3. 显示：当前语言下 `ItemProto.name`；缺失名回退 `#itemId`。
4. 串接：各名称间恰好一个空格，没有逗号。
5. 历史兜底：仅当当前内容为空且 `lastNonEmptyItemIds` 非空时，前缀当前语言前缀 + 一个空格 + 历史列表；前缀和前导空格不计 30。
6. 30 个显示字符：使用同一文本元素计数函数；超过 30 时取前 30 文本元素并在末尾追加 ASCII `...`（不计）；恰好 30 不追加；允许切断物品名内部。
7. 前缀：中文 `（之前）`，英文 `(previously)`；均为前缀 + 空格，前缀连空格不计入。
8. 名称输入：同样按文本元素限制 30；空名称保存为空字符串；名称行空则提示中省略名称行。
9. 如果历史列表为空且名称为空、当前为空，提示没有任何内容；建议不显示空提示框。
10. 中文/英文/数字/空格/标点均为一个文本元素；使用 `System.Globalization.StringInfo`/等价逻辑，不按字节数。

## 9. 测试与风险

### 9.1 阶段 1–6 必须验证

- 原版功能回归：见需求文档测试计划；重点对比原 1.7.0 的 UI 行为。
- DB：
  - 打开/关闭面板全量更新、缺失清理；
  - hover/mod 打开/原生窗口关闭触发；
  - 自动 UI 刷新不写 DB；
  - 退出/暂停/全屏不触发写盘；
  - 每存档独立、重启保留；
  - 损坏 JSON/非法字段的容错；
  - 存档切换时重载。
- 身份：
  - 正常存储重载后名称/访问记录保留；
  - 拆除后不误保留；
  - ID 回收场景；
  - 同位置同旋转重建的不可区分性记录在限制中。
- 名称 UI：
  - 焦点/失焦、文本保留、重新聚焦；
  - Enter/Esc、取消、关闭面板边界；
  - 30 文本元素限制、IME 中文输入、粘贴截断；
  - 输入时 WASD/快捷键/F9 不穿透；
  - IME 组合状态下 Enter。
- 提示：
  - 当前/历史/空/长列表/前缀/省略号/分隔符/排序；
  - 名称空、箱子非空；两者都空；
  - 切换语言；
  - 与掉落物提示共存。
- 访问记录：
  - 只记录成功打开；移出/重新加入顺序；全量过滤；缺失清理；默认首 tab。
- 定位：
  - 同星球设置标记并关闭面板；
  - 不同星球/太空文字包含星系与星球、no marker、不跳转；
  - 目标位置正确、标记替换旧位置、无追踪；
  - 目标缺失；不在星球；游戏暂停/全屏；
  - 标记在预期视图的可见性（阶段 5 实测）。
- 原版比较：
  - 掉落物拿取边界/背包满；储物箱分类、数量缩写、排序/缩放；
  - 远程原窗与观察目标、Esc 抑制。
- 性能：
  - 全量扫描只在 open/close；无定时 DB 全扫；
  - hover 不每帧写盘；
  - 大存档下 JSON 写盘开销；建议在性能测试中记录。
- 黑雾掉落 `KeepEnemyDrops` 可选补丁行为。
- 卸载原 mod 后完整回归。

### 9.2 风险

- 采用原版身份 `planetId:storageId` 后，storageId 回收复用会令旧元数据跟随新箱子；用户已接受此限制。
- 位置/旋转纳入键会造成数据对实体重建更敏感；需要在实际存档验证稳定性。
- IMGUI+IME+焦点/输入拦截是新的 UI 领域，和原版纯 uGUI InputField 不同；需实测。
- 战场分析基站 `BattleBase` 内部仓储是否在某些流程下显示不同、是否与原生常规储物窗口完全兼容，需要实测。
- 定位标记的可见范围/打开星图行为需要实测；API 本身已确认是右键路径。
- 原版面板 60Hz 扫描 + 新增开/关全量扫描在超大存档下的性能需观察。
- 原版没有源码；所有对等行为都需以反编译和实机对比为准。
- 旧 mod 与新 mod 若同时启用可能冲突；最终必须卸载旧 mod。
- 名称、位置、ID 等数据都是新功能，无旧数据迁移；但安装/测试必须备份用户原存档和配置。

## 10. 用户确认结果（2026-12-17）

用户已确认阶段 0 审计，并对原建议事项作出以下决定；未特别提出的项目按推荐项执行：

1. **稳定身份**：使用原版 [RemoteStorage] 的仓储身份 `planetId:storageId`（原 `StorageInfo.Key`），不添加 entityId/位置/朝向等复合字段。为避免不同星球 storageId 冲突，保留原版中的 `planetId` 前缀；接受 storageId 回收复用的限制。
2. **已移除的旧功能**：不重新实现搜索、分类/星球过滤、远程手持/背包搬运等当前 UI 无入口的旧代码；以当前 1.7.0 可见功能为对等范围。
3. **悬浮 DB 更新频率**：鼠标每次进入一个新储物格时更新并写盘；持续悬停时提示可读当前内容，但不逐帧写盘。
4. **`ShowEmptyBoxes=false` 与“远程访问过的”**：访问记录页签永不隐藏空箱；始终显示所有已访问设备。该配置只影响原分类页签。
5. **异星球/太空提示时面板是否保持打开**：保持打开并显示文字提示；只有同星球成功设置标记后才自动关闭面板。
6. **右击“定位”是否打开行星视图**：不自动打开行星视图，只设置游戏原生目的地标记。
7. **重命名界面形态**：**增加明确的“保存”按钮**；Enter/Esc/保存都会提交并关闭名称界面，Cancel 丢弃，点击输入框外只失焦。
8. **退出游戏与名称草稿**：接受退出游戏不保存未提交的名称草稿，也不执行退出写盘。

阶段 0 已据此确认通过，可开始阶段 1。

## 11. 阶段 1 预置

阶段 1 需要的目标结构（暂定，具体在阶段 1 实现）：

- 新项目程序集：`QuickRemoteStorageBox`
- 命名空间：`QuickRemoteStorageBox`
- GUI：IMGUI，保留原作视觉和交互
- 依赖：`Assembly-CSharp`、UnityEngine modules、BepInEx、0Harmony、Newtonsoft.Json（数据功能）
- 配置：新 GUID + 原版键名/默认值
- 核心模块：
  - `Plugin` + Harmony patches；
  - `ModConfig`；
  - `StorageScanner` / `StorageInfo` / `ItemDb`；
  - `NativeStorage`；
  - `DropState` / trash helpers；
  - `UiKit` / `MainWindow`；
  - 后续新增 `StorageDatabase`、`Locate`、`Rename`、`Visited`。
- 构建脚本/工程文件将在阶段 1 验证后提交。

## 12. 产物与引用

- 需求与开发方案：`docs/plans/2026-12-17-requirements-and-development-plan.md`。
- 工作区反编译参考（不纳入产品仓库）：
  - `C:\Users\77140\.dsh\cyberpunk2077\dsp\RemoteStorage-1.7.0-decompiled`
  - `C:\Users\77140\.dsh\cyberpunk2077\dsp\game-api-decompiled`
- 原版主要涉及文件：
  - `RemoteStorage\Plugin.cs`
  - `RemoteStorage\AppState.cs`
  - `RemoteStorage\ModConfig.cs`
  - `RemoteStorage\DropState.cs`
  - `RemoteStorage.Game\StorageInfo.cs`
  - `RemoteStorage.Game\StorageScanner.cs`
  - `RemoteStorage.Game\NativeStorage.cs`
  - `RemoteStorage.Game\ItemDb.cs`
  - `RemoteStorage.Game\TrashAccess.cs`
  - `RemoteStorage.Game\TrashStats.cs`
  - `RemoteStorage.Game\TrashTaker.cs`
  - `RemoteStorage.UI\MainWindow.cs`
  - `RemoteStorage.UI\UiKit.cs`
  - `RemoteStorage.UI\PanelLayout.cs`
  - 各个 `UIStorageWindow*Patch.cs` / `UIGame*Patch.cs`
- 游戏 API 涉及：
  - `UIGlobemap.LocateLogic` / `SetLocationTracking`
  - `WarningSystem.NewWarningData` / `RemoveAllLocationTracking`
  - `FactoryStorage` / `StorageComponent`
  - `PlanetFactory` / `EntityData`
  - `UIStorageWindow`
  - `VFInput.UpdateGameStates`
  - `BattleBaseComponent`

[RemoteStorage]: https://thunderstore.io/c/dyson-sphere-program/p/privat_mod/RemoteStorage/
[RemoteStorage 1.7.0]: https://thunderstore.io/c/dyson-sphere-program/p/privat_mod/RemoteStorage/
