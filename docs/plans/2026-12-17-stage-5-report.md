# Stage 5 — 定位功能

- 日期：2026-12-17
- 状态：**阶段 5 已实现、构建并完成一次启动中的主要实机验证；同星球、异星球、右键菜单与标记路径通过；太空和缺失设备分支未在本次启动中完成实机验证，留待最终回归补测**
- 分支：`develop`
- 基线：阶段 4 提交 `c0b456a`
- 目标版本：`1.0.0`
- 游戏内验证构建：`F14DE9A3C425A24DA7D4B4F3FA4A24260B7B933DBD7C434A061120529D5C99CF`
- 当前安装的构建：同上（测试结束后未再修改代码）
- 后续：阶段 6 最终回归已补测缺失设备清理（临时测试辅助删除目标）和强制太空状态（`localPlanet == null`）下的定位提示；测试方式与限制见 [阶段 6 报告](2026-12-17-stage-6-report.md)。

## 1. 本阶段交付

### 1.1 新增与修改

| 文件 | 变更 |
| --- | --- |
| `src/Game/LocateService.cs` | 新增：解析活设备、判断当前星球/太空、计算目标地表位置、调用 `UIGlobemap.SetLocationTracking`、验证原生位置标记、分类定位结果 |
| `src/Data/SaveDatabase.cs` | 新增 `TryRemoveMissingDevice`：仅在全量扫描完整且目标键确实不在当前游戏仓储集合时删除该设备记录 |
| `src/UI/MainWindow.cs` | 全页签增加“定位”菜单项；保存右键目标快照；定位结果处理；定位提示条；安全刷新界面 |

### 1.2 目标解析与分类

`LocateService.TryLocate` 使用当前游戏数据重新解析目标：

- 通过当前 `GameMain.data.factories` 查找目标星球工厂；
- 校验 `FactoryStorage.storagePool`、`storageCursor`、目标 `storageId`、`StorageComponent.id`、`entityId` 和 `EntityData.id`；
- 判定当前是否在目标星球：
  - `GameMain.localPlanet != null`
  - 且 `localPlanet.id == box.PlanetId`
  - 且 `!GameMain.mainPlayer.sailing`（正常游戏逻辑中 `Sail` 只在 `localPlanet == null` 时成立；该条件作为额外保护）。
- 结果分类：
  - `Marked`：目标在本地星球，且原生位置标记设置并验证成功；
  - `Travel`：目标在异星球，或玩家在太空；只给出文字提示；
  - `Missing`：目标星球工厂已加载，但目标 storage/entity 已无法解析；
  - `Unavailable`：目标工厂/星球数据暂时不可用，不能确认设备不存在；
  - `MarkerFailed`：同星球且目标存在，但原生标记未成功设置。
- 异星球/太空下，如果目标星球工厂未加载，不会把目标判为“缺失”，而是给出前往提示。这是为了满足“不把未加载星球当设备消失”。
- 若目标工厂已加载且目标确实解析不到，则即使当前是异星球/太空，也会按 `Missing` 处理。

### 1.3 原生目的地标记

- 同星球时按原版 `UIGlobemap.LocateLogic` 的实体路径计算位置：
  - `normalized = entity.pos.normalized`
  - `radius = planet.realRadius`
  - 非气态星球且 `planet.data != null` 时，`radius = planet.data.QueryModifiedHeight(entity.pos)`
  - `localPos = normalized * (radius + 0.2f)`
- 查询标记图标使用 `entity.protoId`；设置调用：
  - `UIRoot.instance.uiGame.globemap.SetLocationTracking(box.PlanetId, localPos, detailId)`
- 设置后立即在 `WarningSystem.warningPool` 中验证：存在活动条目，`signalId == WarningData.LOCATION_SIGNALID`、`state == 1`、`astroId`、`detailId1` 与位置一致，才返回成功。
- 不维护自己的标记状态，不做持续追踪。
- 不调用 `UIGlobemap.OpenGlobemap`，不自动打开行星视图。
- 已有标记由游戏 API 自己清除并重建；本 mod 不额外管理。
- 标记验证失败时显示失败提示并保持面板打开；只有 `Marked` 才设置面板关闭请求。

### 1.4 右键菜单

- 所有设备页签（Visited、建筑、原材料、混合、空箱、建筑掉落、材料掉落）的右键菜单顺序：
  1. 重命名
  2. 定位
  3. 移出访问记录（仅 Visited）
- 非 Visited 页签为两项（重命名、定位）。
- Visited 为三项。
- 左键打开储物箱、悬浮提示、名称编辑等既有行为未被定位菜单改变。

### 1.5 缺失设备处理

`SaveDatabase.TryRemoveMissingDevice(key, out confirmedMissing)`：

- 仅在运行时、已加载、数据库可用时执行；
- 使用 `StorageScanner.TryCollectAllContents` 做全工厂、全仓储扫描；
- 扫描不完整（任一工厂/仓储读取失败）时不删除；
- 目标键仍存在于完整扫描结果时不删除；
- 确认完整扫描中不存在该键后，只删除该设备的整条数据库记录并写盘；
- 不更新任何设备的当前物料历史，避免把缺失清理变成额外的内容更新触发点；
- 定位时显示“目标设备已不存在”提示，并触发一次普通界面刷新，使已消失的设备从网格移除。

### 1.6 提示文字与面板行为

- 异星球/太空：信息样式提示，如
  - 中文：`请前往 {星系名} - {星球名}`
  - 英文：`Please travel to {Star System} - {Planet}`
- 缺失：错误样式提示 `目标设备已不存在：{0} - {1}`。
- 不可用：错误样式提示 `无法定位：目标设备暂时不可用（{0} - {1}）`。
- 标记设置失败：错误样式提示 `无法设置目的地标记：{0} - {1}`。
- 提示显示在面板底部；持续 10 秒后自动消失（与掉落物结果提示的风格一致）。
- 只有 `Marked` 成功时自动关闭面板；其他结果均保持面板打开。
- 所有分支都不会打开星图/行星视图。
- 名称优先使用当前解析到的 `StarData.displayName` / `PlanetData.displayName`；解析不到时使用右键时保存的名称快照。

**名称拼接观察**：游戏内 `PlanetData.displayName` 本身包含星系名，例如 `杜鹃座β - 1号星`，因此按 `请前往 <星系名> - <星球名>` 拼接后实际显示为：

`请前往 杜鹃座β - 杜鹃座β - 1号星`

当前实现同时包含星系名和星球完整显示名；是否要去掉重复前缀需确认。

## 2. 游戏内验证

环境：Dyson Sphere Program `0.10.35.29659`，BepInEx `5.4.23.3`，Steam 启动，中文界面。阶段 5 只启动一次游戏；测试存档为 `20261215`。

测试前准备了三条带名称/访问时间的记录，用于在 Visited 中直接找到三种目标：

| 记录 | 名称 | firstAccessUtc | 预期 |
| --- | --- | --- | --- |
| `201:1` | 外地设备 | 2026-12-17T04:00:00Z | 异星球目标 |
| `103:34` | 本地设备 | 2026-12-17T04:01:00Z | 当前星球目标 |
| `103:1` | 本地设备2 | 2026-12-17T04:02:00Z | 当前星球第二目标 |

| 验证项 | 结果 |
| --- | --- |
| 构建与加载 | 通过；`F14DE9A3...`，插件正常加载，无编译错误 |
| 种子数据库载入 | 通过；Visited 显示 3 个格子，顺序为 `201:1`、`103:34`、`103:1` |
| 自定义名称 | 通过；分别悬浮显示“外地设备”“本地设备”“本地设备2” |
| 内容刷新 | 通过；三个记录分别显示/更新为 2205（太阳能板）、2203（风力涡轮机）、2001（传送带） |
| Visited 菜单项数 | 通过；显示“重命名 / 定位 / 移出访问记录” |
| 异星球定位 | 通过；右键 `201:1` → 定位，面板保持打开 |
| 异星球提示内容 | 通过；显示 `请前往 杜鹃座β - 杜鹃座β - 1号星`，同时包含星系名和星球显示名 |
| 异星球不自动跳转 | 通过；没有自动打开星图/行星视图 |
| 异星球不生成标记 | 通过（行为观察）；此操作后未出现新的目的地标记，后续同星球定位才出现标记 |
| 当前星球定位 | 通过；右键 `103:34` → 定位，设置标记后面板自动关闭 |
| 自动关闭时机 | 通过；只有标记成功后关闭，面板未在其他分支关闭 |
| 不自动打开行星视图 | 通过；定位成功后仍是游戏世界视图，未自动进入行星视图 |
| 标记可见性 | 通过；世界顶部出现带目标建筑图标的目的地指示；按 `V` 后的行星视图中可见原生 `地点` 标记和伊卡洛斯位置标记 |
| 标记持久性 | 通过；面板关闭并重新打开后，目的地指示仍存在 |
| 标记替换 | 通过；再定位 `103:1` 后，面板关闭，顶部目的地标记的图标从风力涡轮机变为传送带，旧位置不再保留为该 mod 的标记 |
| 标记图标 | 通过；使用目标实体 `protoId`，不是统一占位图标 |
| 定位日志 | 通过；记录 `定位成功：103:34 -> 翼宿九 - 翼宿九 - 3号星` 与 `定位成功：103:1 -> 翼宿九 - 翼宿九 - 3号星` |
| 其他日志错误 | 无本 mod 异常或错误 |
| 最终内容数据 | 通过；`201:1 = [2205]`、`103:34 = [2203]`、`103:1 = [2001]`，首次访问与名称保留 |
| 测试数据恢复 | 通过；测试后恢复 `Save` 与配置文件，测试数据库目录已移出游戏配置目录 |

### 2.1 本次启动的中断

完成上述定位测试后，尝试通过持续按空格飞离地面以进入太空。在飞行测试期间游戏会话以正常退出路径结束：

- `UIRunner.HandleApplicationQuit()` 与 `GameMain.OnDestroy()` 出现在 Unity 日志中；
- BepInEx 日志记录了原 mod 与新 mod 的 `已卸载`；
- 没有本 mod 的未处理异常、错误或“定位/标记失败”异常记录。

因此本次没有获得进入太空后的界面证据；太空分支（包括目标星球工厂未加载时应给出异星球提示）以及缺失设备分支未在实机中完成验证。为遵守减少游戏启动次数的要求，阶段 5 没有为此另开第二次启动，计划在阶段 6 最终回归中补测。

## 3. 构建与测试产物

- 最终游戏内测试 DLL 与当前安装 DLL 相同：`F14DE9A3C425A24DA7D4B4F3FA4A24260B7B933DBD7C434A061120529D5C99CF`。
- 阶段 5 未再增加独立纯文本测试；阶段 4 的 `TextTests` 仍通过。
- 备份：`C:\Users\77140\.dsh\cyberpunk2077\dsp\backup-20261217-2201-before-quickrs-stage5-test\`
- 测试产物：`C:\Users\77140\.dsh\cyberpunk2077\dsp\quickrs-stage5-artifacts\`
  - `db-after-stage5-test\`（最终测试数据库）
  - `Save-after-stage5-test\`（测试后的存档副本）
  - `LogOutput-stage5-test.log`
  - `output_log-stage5-test.txt`
  - `QuickRemoteStorageBox.stage5-tested-F14DE9A3.dll`
- 测试存档中的 `20261215` 已恢复到启动前状态；测试数据库已从 `BepInEx\config\top.valiantxavier.quick-remote-storage-box` 移除。

主要截图（位于 `C:\Users\77140\.dsh\cyberpunk2077\dsp\`）：

- `quickrs-stage5-open.png`（种子数据、Visited 三格）
- `quickrs-stage5-hover-first.png` / `hover-second.png` / `hover-third.png`（名称与内容）
- `quickrs-stage5-menu-first.png`（Visited 三项菜单）
- `quickrs-stage5-travel-message.png`（异星球文字提示）
- `quickrs-stage5-marked-close.png`（同星球定位后面板关闭）
- `quickrs-stage5-after-research.png`（世界视图目的地标记）
- `quickrs-stage5-planetview.png`（行星视图）
- `quickrs-stage5-reopen.png`（标记持久性）
- `quickrs-stage5-marked-third.png`（第二次同星球定位，图标变化）
- `quickrs-stage5-planetview-third.png`（第二次定位后的行星视图）
- `quickrs-stage5-space-8s.png` / `quickrs-stage5-space-16s.png`（大气层飞行阶段，未进入太空）

## 4. 测试限制与待确认

1. **太空分支**：代码路径为“异星球/太空且无可用星球工厂时不删除记录、只显示前往提示”，但本次未在真正 `Sail` 状态下实机验证。计划在最终回归中补测。
2. **缺失设备分支**：`Missing` 与 `TryRemoveMissingDevice` 未能在本次测试中构造真实消失场景；代码仅在完整全量扫描确认缺失后删除，且不会把未加载星球当缺失。计划在最终回归或用可控测试构造补测。
3. **名称重复**：`请前往 杜鹃座β - 杜鹃座β - 1号星` 同时包含两个必需名称，但存在星系名重复。若希望改为 `请前往 杜鹃座β - 1号星` 之类的去重显示，请确认。
4. **提示持续时间**：当前为 10 秒自动消失；如果“保留在面板中”要求一直保留到面板关闭，需要调整。
5. **其他页签定位入口**：Visited 已实测三项菜单；非 Visited 页签在阶段 4 只实测过旧菜单中的“重命名”，本次未重新逐页签点击定位。代码按同一右键菜单路径对所有设备页签生效，计划在最终回归补测。
6. **英文界面**：英文提示和菜单文字由 `Locale.T` 提供，本次未切换英文实机验证。
7. **阶段 4 确认**：阶段 4 的确认问题尚未收到单独回复；阶段 5 是在持续开发目标下继续的。阶段 5 仍需用户确认。

## 5. 下一步

阶段 6 最终回归计划包含：

- 在已移除/禁用原 [RemoteStorage] 的环境中运行新 mod；
- 补测太空分支、其他页签定位、英文界面以及缺失设备清理；
- 全功能回归、性能检查、README/CHANGELOG/LICENSE/鸣谢、版本 1.0.0、发布包；
- 备份原 mod 后处理原 [RemoteStorage] 的启用状态；
- 最终确认后再进行发布或推送。

[RemoteStorage]: https://thunderstore.io/c/dyson-sphere-program/p/privat_mod/RemoteStorage/
[RemoteStorage 1.7.0]: https://thunderstore.io/c/dyson-sphere-program/p/privat_mod/RemoteStorage/
