# Stage 6 — 最终回归、发布与安装清理

- 日期：2026-12-17
- 修订：2026-12-18（按用户要求移除对 [RemoteStorage 1.7.0] 的许可证陈述，改为鸣谢灵感与 UI；README/Thunderstore 文档强调三个新功能及痛点；重新打包发布包）
- 状态：**实现、构建、最终回归、发布包和本地安装清理已完成；v1.0.0 已就绪，等待用户最终签收**
- 分支：`develop`（最终发布提交后创建 `release/v1.0.0`，并同步 `main`）
- 基线：阶段 5 提交 `9f76bfb`
- 目标版本：`1.0.0`
- 最终构建：`F14DE9A3C425A24DA7D4B4F3FA4A24260B7B933DBD7C434A061120529D5C99CF`
- 当前安装构建：同上

## 1. 发布交付物

| 交付物 | 位置 |
| --- | --- |
| 源码工程 | 本仓库（`develop` / `release/v1.0.0` / `main`） |
| README | [README.md](../../README.md) |
| CHANGELOG | [CHANGELOG.md](../../CHANGELOG.md) |
| LICENSE | [LICENSE](../../LICENSE) |
| 鸣谢说明 | [ACKNOWLEDGEMENTS.md](../../ACKNOWLEDGEMENTS.md) |
| 发布包 | `C:\Users\77140\.dsh\cyberpunk2077\dsp\releases\QuickRemoteStorageBox-1.0.0.zip` |

发布包内容：

- `BepInEx\plugins\QuickRemoteStorageBox\QuickRemoteStorageBox.dll`
- `BepInEx\plugins\QuickRemoteStorageBox\QuickRemoteStorageBox.install.txt`
- `README.md`
- `CHANGELOG.md`
- `LICENSE`
- `ACKNOWLEDGEMENTS.md`
- `docs\plans\`（阶段 0–6 文档）

版本保持 `1.0.0`：代码中 `BepInEx` 插件版本为 `1.0.0`，AssemblyVersion/FileVersion 为 `1.0.0.0`。

## 2. 本地安装清理

### 原 [RemoteStorage]

原插件和配置已从活动路径移除，并保留备份：

- 备份目录：`C:\Users\77140\.dsh\cyberpunk2077\dsp\backups\RemoteStorage-1.7.0-installed-20261217-2215\`
- 备份压缩包：同目录的 `RemoteStorage-1.7.0-installed-20261217-2215.zip`
- 备份内容：
  - `RemoteStorage\RemoteStorage.dll`
  - `RemoteStorage\RemoteStorage.install.txt`
  - `com.yourname.remotestorage.cfg`
  - `RESTORE.txt`
- 已移除：
  - `BepInEx\plugins\RemoteStorage`
  - `BepInEx\config\com.yourname.remotestorage.cfg`

最终游戏环境只保留新 mod 的插件：

```text
BepInEx\plugins\QuickRemoteStorageBox\QuickRemoteStorageBox.dll
```

原 [RemoteStorage] 的配置/数据没有迁移到新 mod；新 mod 使用独立 GUID 的配置和数据库。

### 新 mod 本地配置

最终配置文件：`BepInEx\config\top.valiantxavier.quick-remote-storage-box.cfg`

- `General.Hotkey = Alpha1 + LeftAlt`（本地覆盖，保持物理 `LeftAlt+1`）
- `General.Language = auto`
- 其余配置项保持默认值：`RefreshHz = 60`、`ShowEmptyBoxes = true`、`ShowAllPlanets = true`、`Drops.SortByCount = false`、`Drops.KeepEnemyDrops = false`、`Window.X/Y = -1`、`Window.W/H = 798/580`。
- 最终配置副本保存在 `quickrs-stage6-artifacts\top.valiantxavier.quick-remote-storage-box.final.cfg`。

### 测试辅助程序

最终回归使用了一个临时测试辅助插件（`top.valiantxavier.quickrs-test-helper`），用于：

- `F6`：调用游戏原生 `PlanetFactory.RemoveEntityWithComponents` 删除当前星球的 storage 1（`103:1`），构造设备缺失场景；
- `F5`：调用游戏原生 `GameData.LeavePlanet()` 构造 `localPlanet == null` 的太空状态。

该辅助程序在测试后已从 `BepInEx\plugins\QuickRSTestHelper` 删除；其源码和二进制保存在 `quickrs-stage6-artifacts\testhelper-QuickRS\`，不属于发布包。

## 3. 最终回归环境

- Dyson Sphere Program `0.10.35.29659`，BepInEx `5.4.23.3`，Steam 启动。
- 原 [RemoteStorage] 已被禁用/移除；BepInEx 日志的插件加载列表中不再出现 `Remote Storage`。
- 新 mod 配置临时设为 `Language = en`、`Hotkey = Alpha1 + LeftAlt`，以便在最终回归中覆盖英文界面和本地热键。
- 测试存档：`20261215`。
- 测试数据库预置三条记录：`201:1`、`103:34`、`103:1`（含名称和不同的首次访问时间）。
- 最终回归只启动一次游戏；测试后恢复存档和新 mod 配置，测试数据库已移出游戏配置目录。

## 4. 最终回归结果

| 验证项 | 结果 |
| --- | --- |
| 原版 mod 未加载 | 通过；BepInEx 插件列表无 [RemoteStorage]，只有本 mod 和测试辅助程序等 |
| 新 mod 加载 | 通过；显示 `Quick Remote Storage Box`，语言 English，热键 `Alpha1 + LeftAlt` |
| 最终构建与测试构建一致性 | 通过；安装的 DLL 哈希为 `F14DE9A3...`，与阶段 5 构建相同 |
| Alt+1 热键 | 通过；用物理 Alt+1 打开新 mod 面板 |
| Visited 默认页签 | 通过；打开后默认选中 Visited |
| 英文菜单 | 通过；`Visited`、`Rename`、`Locate`、`Remove from visited` 等显示正确 |
| 英文名称界面 | 通过；名称窗口标题 `Rename`、按钮 `Cancel` / `Save`，取消后不修改 |
| Visited 右键菜单 | 通过；三项：Rename / Locate / Remove from visited |
| 非 Visited 右键菜单 | 通过；Buildings 页签只有 Rename / Locate 两项 |
| 异星球定位（Visited） | 通过；`201:1` 显示英文提示，面板保持打开 |
| 同星球定位 | 通过；`103:34` 设置原生标记后面板关闭 |
| 不自动打开行星视图 | 通过；定位后保持游戏世界视图 |
| 目的地标记 | 通过；顶部出现带建筑图标的位置指示，重新打开面板后仍在 |
| 缺失设备 | 通过；辅助程序删除 `103:1` 后，右键 Locate 显示 `Target device no longer exists: 翼宿九 - 翼宿九 - 3号星`，面板保持打开 |
| 缺失清理 | 通过；日志为 `定位目标不存在：103:1；已删除记录`；Visited 单元从 3 个变为 2 个；测试数据库不再有 `103:1` |
| 太空状态（强制） | 通过；辅助程序调用 `LeavePlanet()` 后日志 `localPlanet=null`，定位 `201:1` 显示 `Please travel to 杜鹃座β - 杜鹃座β - 1号星`，面板保持打开 |
| 自然飞行进入太空 | 未达到 `localPlanet == null`；持续按空格只能达到大气层内飞行高度。需通过游戏原生离开星球/传送流程进入太空 |
| 同星球目标在太空状态下的定位 | 未完成：强制 `LeavePlanet` 后玩家位置仍在星球附近，游戏随后自动重新进入本地星球，第二次测试时已不是太空状态 |
| 原生储物箱打开 | 通过；`201:1` 打开原生 `小型储物仓`；BepInEx 日志记录 `NativeStorage: 已打开远程储物箱 #573 (storageId=1, planet=201)` |
| 名称/提示/内容 | 通过；预置名称与内容显示，内容库保留 `201:1` 和 `103:34` |
| 日志错误 | 未发现本 mod 未处理异常或错误 |
| 性能观察 | 4K、密集存档、多个其它 mod 同时加载、面板打开时约为 56–65 FPS（游戏性能覆盖层）；没有本 mod 相关异常 |
| 测试后恢复 | 通过；存档恢复，测试数据库移出，临时辅助插件移除，最终配置保留 |

### 4.1 关于太空状态

按空格向上飞行可以进入高空（相机远离地面），但本次 60 秒持续飞行仍未达到 `GameMain.localPlanet == null`；随后使用辅助程序调用游戏原生 `GameData.LeavePlanet()`，日志显示 `localPlanet=null`，并在该状态下完成定位提示验证。

- 这验证了本 mod 的太空分支：`localPlanet == null` 且目标存在时，只显示包含星系名和星球显示名的文字提示，保持面板打开，不生成新标记。
- 未验证的是玩家通过正常星系/行星航行流程抵达太空时的完整 UI 场景（例如星图是否隐藏面板、实际航行中的工厂加载状态）。
- 强制 `LeavePlanet` 后，玩家位置仍在星球附近；游戏随后恢复了本地星球状态。因此该状态下没有再次验证“同星球目标在太空只提示”，但该判断完全由 `localPlanet`/`sailing` 决定，已由 `201:1` 的太空状态测试路径覆盖。

### 4.2 关于缺失清理

- 测试辅助程序调用游戏原生 `PlanetFactory.RemoveEntityWithComponents(1317, false)` 删除了 `103:1` 的设备。
- 随后在该设备仍处于右键目标快照的情况下调用定位，得到缺失提示；完整全量扫描确认该键不存在后，`SaveDatabase.TryRemoveMissingDevice` 删除了整条记录。
- 该测试脚本不属于发布内容；真实用户无法通过本 mod 界面构造这种“已选中但马上被拆除”的竞争场景，但代码路径按原提案的完整扫描保护执行。

## 5. 未修改代码后的最终验证

- 阶段 6 没有修改 `src/`；阶段 5 的构建 `F14DE9A3...` 直接作为最终构建。
- 由于未重新构建，安装的 DLL 与阶段 5 验证的 DLL 相同。
- 最终配置、文档和临时测试辅助程序不会改变插件二进制。

## 6. Git 发布

- 最终文档和阶段报告已提交；`main`、`develop`、`release/v1.0.0` 指向同一发布提交（包含本报告）。
- 按既定计划不创建 tag、不创建 GitHub Release。
- 远端：`git@github.com:XSun771/dsp-quick-remote-storage-box.git`。
- 本环境直接访问 `github.com:22` 的连接被对端关闭；通过 `ssh.github.com:443` 成功认证并推送。`origin` 的既有 SSH 配置保持不变。
- 远端 `main` 原有 GitHub 初始 LICENSE 提交（版权行 `X.Sun`）已合并进最终历史；发布树中的 LICENSE 保留本项目确认的 `Copyright (c) 2026 XSun771`。[RemoteStorage 1.7.0] 的鸣谢和发布页链接见 `ACKNOWLEDGEMENTS.md` 与 README；不再对其许可证作陈述。
- 最终提交哈希和远端引用以 `git log` / `git ls-remote` 为准。

## 7. 遗留与限制

- 按空格自然飞行未达到 `localPlanet == null`；太空分支通过强制游戏原生 `LeavePlanet()` 验证，实际星图航行过程未覆盖。太空状态测试时目标星球工厂仍处于加载状态；目标工厂未加载时的太空定位提示分支未单独验证。
- 同星球定位在强制太空状态下的自动回落到本地星球导致未单独验证；`201:1` 的太空定位提示路径已验证。
- 缺失设备通过测试辅助删除构造；真实游戏中该竞争场景较难手动复现。
- 阶段 0–5 的完整对等功能已在各阶段报告记录；最终回归重点覆盖发布环境、英文界面、热键、定位、缺失清理、太空状态和原生窗口，不重复全部历史回归项。
- 定位提示仍显示游戏原生的 `星系名 - 星球显示名`，星球显示名通常包含星系名，故可能出现重复；提示约 10 秒后自动消失。
- 用户尚未单独确认阶段 4/5 的确认项；本项目按持续开发目标推进到 v1.0.0，最终签收待用户完成。

## 8. 主要截图

- `quickrs-stage6-open-alt1.png`（Alt+1 打开英文界面，Visited 三格）
- `quickrs-stage6-hover.png`（英文界面自定义名称 + 物料）
- `quickrs-stage6-menu.png`（Visited 三项菜单）
- `quickrs-stage6-travel.png`（英文异星球提示）
- `quickrs-stage6-marked.png`（同星球标记并关闭面板）
- `quickrs-stage6-buildings-tab.png`、`quickrs-stage6-buildings-menu.png`（非 Visited 菜单）
- `quickrs-stage6-rename-en.png`（英文名称界面）
- `quickrs-stage6-missing-menu.png`、`quickrs-stage6-missing-result.png`（缺失清理）
- `quickrs-stage6-space-panel.png`、`quickrs-stage6-space-travel.png`（强制太空状态定位）
- `quickrs-stage6-native-open.png`（原生储物箱）

[RemoteStorage]: https://thunderstore.io/c/dyson-sphere-program/p/privat_mod/RemoteStorage/
[RemoteStorage 1.7.0]: https://thunderstore.io/c/dyson-sphere-program/p/privat_mod/RemoteStorage/
