# Stage 1 — 新工程骨架与核心储物箱浏览器基线

- 日期：2026-12-17
- 状态：**阶段 1 已完成并经用户确认（保留 Esc 防暂停修复，进入阶段 2）**
- 分支：`develop`
- 基线：阶段 0 确认提交 `f61c441`
- 目标版本：`1.0.0`

## 1. 本阶段交付

### 1.1 工程与构建

- 新增 `build.ps1`：使用本地 Roslyn `csc.exe` 编译，引用 .NET Framework 4.8 参考程序集、游戏 DLL、BepInEx、Harmony、UnityEngine 模块及 Newtonsoft.Json。
- 新增 `src/` 源工程，程序集名 `QuickRemoteStorageBox`。
- 插件身份：
  - 显示名：`Quick Remote Storage Box`
  - GUID：`top.valiantxavier.quick-remote-storage-box`
  - 版本：`1.0.0`
  - 输出：`bin/QuickRemoteStorageBox.dll`（构建产物不提交 Git）。
- 新增 `src/Properties/AssemblyInfo.cs`。

构建命令（本机验证）：

```powershell
$env:DSP_GAME_DIR = 'E:\Games\SteamGames\steamapps\common\Dyson Sphere Program'
$env:CSC_EXE = 'C:\Users\77140\.dsh\cyberpunk2077\dsp\tools\roslyn\tasks\net472\csc.exe'
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\build.ps1
```

构建结果：成功，`bin/QuickRemoteStorageBox.dll`，约 41 KB。

### 1.2 源文件

| 文件 | 作用 |
| --- | --- |
| `src/Plugin.cs` | BepInEx 入口、Harmony 补丁注册、生命周期 |
| `src/ModConfig.cs` | 新 GUID 的配置项与默认值（F9、语言、刷新、范围、窗口等） |
| `src/Locale.cs` | 中英文文本和数量缩写 |
| `src/Log.cs` | BepInEx 日志包装 |
| `src/AppState.cs` | 面板开关、扫描、分类、页签、默认选择、窗口位置状态 |
| `src/Patches.cs` | VFInput、UIGame、UIStorageWindow 的原生远程开箱补丁 |
| `src/EscapeGuard.cs` | 关闭模组面板时吞掉那一次 Esc，防止同时弹出游戏暂停菜单 |
| `src/Game/ItemDb.cs` | 物品原型、图标、名称、建筑分类和格位顺序 |
| `src/Game/ItemStack.cs` | 物品聚合数据 |
| `src/Game/StorageInfo.cs` | 仓储实体信息、物品聚合、分类与排序 |
| `src/Game/StorageScanner.cs` | 扫描 `FactoryStorage.storagePool`，按星球分组 |
| `src/Game/PlanetGroup.cs` | 星球分组 |
| `src/Game/NativeStorage.cs` | 绑定并打开游戏原生 `UIStorageWindow`，远程会话重绑与清理 |
| `src/UI/Fonts.cs` | 中文/英文系统字体选择与回退 |
| `src/UI/PanelLayout.cs` / `PanelMetrics.cs` | 12 列网格、窗口尺寸与可见行计算 |
| `src/UI/UiKit.cs` | 面板、页签、槽位、图标拼合、数量绘制等 IMGUI 主题 |
| `src/UI/UiBlocker.cs` | 鼠标位于面板上时阻挡下层 UGUI 输入 |
| `src/UI/MainWindow.cs` | F9 面板、页签、滚动网格、左键远程开箱、关闭逻辑 |

### 1.3 已实现的行为

- F9 打开/关闭新面板；Esc 关闭；右上角关闭按钮。
- 打开面板时：
  - 读取配置与语言；
  - 清空物品缓存；
  - 扫描全部已加载工厂的仓储；
  - 构建 建筑/原材料/混合/空箱 四类页签（空箱页签仅在存在空箱时出现）；
  - 按当前 `ShowEmptyBoxes` 过滤原版分类；
  - 按原版规则自动选中最多的分类（“Visited 排在第一位并默认选中”留到阶段 3）。
- 面板显示 12 列图标网格，支持垂直滚动、单物品数量、混合箱最多 4 个图标拼合、空箱/未知图标回退。
- 使用原版仓储身份 `planetId:storageId` 作为当前内存键。
- 左键点击储物格：
  - 通过 `NativeStorage.TryOpen` 绑定原生窗口到目标星球的仓储；
  - 自动关闭本 mod 面板；
  - 同时打开玩家背包；
  - 抑制 UI 观察目标变化，并在会话期间重绑原生窗口。
- 已复刻的原版补丁点：
  - `VFInput.UpdateGameStates`
  - `UIGame.OnPlayerInspecteeChange`
  - `UIStorageWindow._OnUpdate`
  - `UIStorageWindow._OnClose`
  - `UIStorageWindow._OnOpen`
  - `UIGame._OnUpdate`
- 新配置自动生成于 `BepInEx\config\top.valiantxavier.quick-remote-storage-box.cfg`，默认值：
  - Hotkey `F9`；
  - Language `auto`；
  - RefreshHz `60`；
  - ShowEmptyBoxes `true`；
  - ShowAllPlanets `true`；
  - Drops 配置与窗口配置已预留。
- 本机测试版已安装：`BepInEx\plugins\QuickRemoteStorageBox\QuickRemoteStorageBox.dll`。
- 原 [RemoteStorage] 仍保持安装与启用（其热键仍为 LeftAlt+1）；最终阶段才卸载。

## 2. 游戏内验证

环境：Dyson Sphere Program 0.10.35.29659，BepInEx 5.4.23.3，加载当前存档；通过 Steam 启动。

验证结果：

1. 新 mod 加载成功；BepInEx 日志记录新 GUID、版本及 6 个 Harmony 挂点。
2. F9 打开新面板；截图确认四类页签、图标网格、数量显示。
3. 点击“建筑”页签后网格切换到建筑分类，页签选择正常。
4. 左键点击一个储物格，日志显示：
   - `Quick Remote Storage Box: NativeStorage: 已打开远程储物箱 #341 (storageId=12, planet=103)`
   - 面板自动关闭，游戏原生 `UIStorageWindow` 正常显示该箱；
   - 玩家背包窗口同时打开。
5. 按 E 关闭原生储物箱窗口，回到游戏场景；无异常日志。
6. F9 可再次打开/关闭面板；Esc 可关闭面板。
7. 按 Esc 关闭面板时不再同时弹出游戏暂停菜单。

测试截图（工作区，不在 Git 仓库中）：

- `C:\Users\77140\.dsh\cyberpunk2077\dsp\quickrs-stage1-f9.png` — F9 面板
- `C:\Users\77140\.dsh\cyberpunk2077\dsp\quickrs-stage1-tab-building.png` — 建筑页签
- `C:\Users\77140\.dsh\cyberpunk2077\dsp\quickrs-stage1-opened-final.png` — 原生远程储物箱窗口
- `C:\Users\77140\.dsh\cyberpunk2077\dsp\quickrs-stage1-esc-closed2.png` — Esc 关闭面板后的游戏画面

日志：

- BepInEx：`E:\Games\SteamGames\steamapps\common\Dyson Sphere Program\BepInEx\LogOutput.log`
- Unity Player：`C:\Users\77140\AppData\LocalLow\Youthcat Studio\Dyson Sphere Program\Player.log`
- 阶段 1 测试期间未发现来自 `Quick Remote Storage Box` 的异常。

测试前的用户数据备份：

- `C:\Users\77140\.dsh\cyberpunk2077\dsp\backup-20261217-before-quickrs-stage1-test\`
  - `Save\`
  - `RemoteStorage-plugin\`
  - `com.yourname.remotestorage.cfg`

游戏已在测试结束后退出。

## 3. 与原版的一处有意差异（需确认）

发现原版 [RemoteStorage 1.7.0] 在面板内按 Esc 关闭面板时，**同时会把游戏暂停**（日志出现 `GameMain.Pause()`，画面进入暂停菜单）。原版代码同样有输入抑制补丁，但实际游戏内会出现这个副作用。

阶段 1 新 mod 加了两帧的 `EscapeGuard`：

- 面板关闭时吞掉该次 Escape；
- 避免它在下一帧被 `GameMain.PausingInputLogic` 读取并暂停游戏；
- 重新打开面板、F9 关闭、普通暂停菜单等其它路径不受影响。

验证结果：新 mod 下按 Esc 只关闭面板，不弹出暂停菜单；原版 [RemoteStorage] 仍会暂停。

**需要用户确认是否保留这个与原版不同的修复。** 建议保留。

## 4. 尚未实现（按阶段计划）

以下均不是阶段 1 的目标，留到后续阶段：

- 阶段 2：
  - 建筑掉落/材料掉落页面、掉落物聚合与“全部拿取”；
  - 面板拖动与缩放、记住位置/尺寸；
  - 设置按钮与显示范围弹出层；
  - 刷新频率循环与结构重扫；
  - 原版风格的完整视觉细节（切角背景、纹理、完整滚动条样式等）。
- 阶段 3：
  - 每存档 JSON 数据库；
  - “远程访问过的”页签、always first、打开默认选中、访问记录、缺失清理；
  - 显示范围对 Visited 的过滤；ShowEmptyBoxes 不影响 Visited。
- 阶段 4：
  - 自定义名称、右键菜单、重命名界面（含保存/取消、失焦不提交、IME、30 字上限）；
  - 悬浮提示、当前/历史物料列表、30 字符截断、五个更新时机。
- 阶段 5：
  - 右键定位、同星球原生目的地标记、异星球/太空文字提示、无后台追踪。
- 阶段 6：
  - 完整回归、性能验证、文档/发布包、卸载原 [RemoteStorage]、最终安装。

## 5. 阶段 1 待用户确认

1. 是否接受阶段 1 的现有范围和实现；
2. 是否保留“Esc 关闭模组面板时不再顺带暂停游戏”的修复；
3. 后续阶段 2 是否按计划开始；
4. 是否允许继续保留现阶段的安装状态：新测试版与旧 [RemoteStorage] 同时安装，直到最终阶段再卸载旧版。

2026-12-17 阶段 1 已获用户确认：接受当前范围、保留 Esc 防暂停修复、进入阶段 2。随后阶段 2 完成并提交；见 [阶段 2 报告](2026-12-17-stage-2-report.md)。

[RemoteStorage]: https://thunderstore.io/c/dyson-sphere-program/p/privat_mod/RemoteStorage/
[RemoteStorage 1.7.0]: https://thunderstore.io/c/dyson-sphere-program/p/privat_mod/RemoteStorage/
