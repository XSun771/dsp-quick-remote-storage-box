# Stage 3 — 存档数据库与“远程访问过的”页签

- 日期：2026-12-17
- 状态：**阶段 3 已完成，等待用户确认**
- 后续：用户未单独选择确认项，但要求减少打开游戏验证次数并在单次启动中验证尽可能多功能；阶段 4 据此继续。
- 分支：`develop`
- 基线：阶段 2 提交 `656722f`
- 目标版本：`1.0.0`

## 1. 本阶段交付

### 1.1 新增与修改

| 文件 | 变更 |
| --- | --- |
| `src/Data/SaveDatabase.cs` | 新增：每存档 JSON 数据库、加载/保存、原子写入、`.bak` 备份、损坏保留与恢复、首次访问记录、移出记录、完整扫描清理 |
| `src/Game/StorageScanner.cs` | 新增 `TryCollectAllKeys`：独立于 UI 显示范围的全量仓储键扫描；任何工厂/仓储不可读时不执行清理 |
| `src/AppState.cs` | 增加 `TabVisited`、`Visited` 列表、数据库打开/关闭触发、首次访问排序、移出记录后的刷新，打开面板默认选中 Visited |
| `src/UI/MainWindow.cs` | 页签栏加入 Visited；打开设备时记录首次访问；Visited 右键菜单“移出访问记录”；右键不再误触原生开箱 |

### 1.2 数据库位置与结构

实际路径：

`BepInEx\config\top.valiantxavier.quick-remote-storage-box\saves\<saveName>.json`

当前存档的数据库文件由 `GameMain.data.gameName` 生成；本次测试中为：

`BepInEx\config\top.valiantxavier.quick-remote-storage-box\saves\20261215.json`

结构：

```json
{
  "schemaVersion": 1,
  "save": "20261215",
  "devices": {
    "103:34": {
      "customName": "",
      "firstAccessUtc": "2026-12-17T12:45:23.0314476+00:00",
      "lastNonEmptyItemIds": []
    }
  }
}
```

- 键沿用原版 `StorageInfo.Key`（`planetId:storageId`），不添加 entityId、protoId 或位置。
- `firstAccessUtc` 是 UTC ISO 时间；只有通过本 mod 打开设备时写入，重复打开不变，移出访问记录时清空，重新加入时取新时间。
- `customName` 与 `lastNonEmptyItemIds` 字段已经写入结构和加载/保存路径，供阶段 4 使用；阶段 3 不提供名称输入、悬浮提示或内容列表更新。
- 设备在不存在、损坏恢复等条件下会保留或整条删除；`customName`/`lastNonEmptyItemIds` 的保留行为已经按最终规则实现。

### 1.3 行为

- “远程访问过的”页签：
  - 位于页签栏第一位；
  - 每次打开面板默认选中，不记忆上次页签；
  - 只显示当前 UI 显示范围内、数据库中拥有有效首次访问时间的设备；
  - 按首次访问时间升序排列；
  - 空箱也显示；`ShowEmptyBoxes=false` 只隐藏原分类空箱页签，不影响 Visited；
  - 没有记录时显示空状态提示。
- 访问记录：
  - 只有通过本 mod 的格子左键打开的仓储才调用 `MarkOpened`；
  - 不因扫描、悬浮、普通游戏内打开或 UI 刷新产生访问记录；
  - 成功打开后记录首次访问并立即写盘；
  - 移出访问记录不删除设备，不影响原分类页签，不删除名称/历史字段。
- 移出访问记录：
  - 仅在 Visited 页签右键菜单中出现；
  - 菜单项为“移出访问记录” / `Remove from visited`；
  - 点击后立即执行，无确认弹窗；
  - 移除访问字段后即使 UI 立即刷新，设备仍留在原分类页签；
  - 若记录无其他字段则整条删除；若有名称/历史字段则保留记录。
- 缺失清理：
  - 打开/关闭面板时使用全量工厂数据收集键；
  - 只有完整扫描成功时才删除数据库中不存在的键；
  - UI 当前星球过滤不参与清理范围；
  - 不再依赖 UI 的自动刷新写数据库。
- 退出登录/退出游戏：
  - 不安装退出时扫描/写盘钩子；
  - 面板关闭且在游戏数据仍有效时执行关闭触发；游戏未加载/退出时不写数据库。
- 写入与备份：
  - 每次变更先写同目录 `.tmp`，再以 `File.Replace` 原子替换主文件；
  - 旧主文件保留为 `<save>.json.bak`；
  - 主文件 JSON 损坏时把损坏文件保留为 `<save>.json.corrupt-<UTC时间>`，尝试从 `.bak` 恢复；
  - 备份不可读时从空数据库开始，并保留损坏文件。
- 右键：
  - Visited 页签右键设备显示“移出访问记录”菜单；
  - 右键不再触发原生开箱（修复了 IMGUI `GUI.Button` 响应右键导致的误触）；
  - 其他页签的右键菜单（重命名、定位）留到阶段 4/5；当前其他页签右键不打开设备。
- 本次没有实现阶段 4/5 功能：名称编辑、名称显示、悬浮提示、上次物料列表更新、定位和定位菜单项。

## 2. 游戏内验证

环境：Dyson Sphere Program 0.10.35.29659，BepInEx 5.4.23.3，Steam 启动。

| 验证项 | 结果 |
| --- | --- |
| 构建 | 成功 |
| 打开面板、默认页签 | 通过；Visited 第一位且默认选中 |
| 空数据库初始 UI | 通过；显示“还没有远程访问过的储物箱” |
| 打开面板时创建数据库 | 通过；生成 `saves/20261215.json`，`devices` 为空 |
| 仅通过 mod 打开才记录 | 通过；从建筑页打开 `103:34` 后首次出现记录；扫描/面板打开未创建设备键 |
| 第二次打开不同设备 | 通过；打开 `201:1`（不同星球）并记录第二个时间 |
| 首次访问排序 | 通过；最早记录 201:1 在重开后的排序中位于后来加入的 103:34 之前 |
| 重复打开 | 通过；再次打开已有 Visited 设备后数据库 SHA-256 不变，未出现新的“记录首次访问”日志 |
| 移出访问记录 | 通过；右键菜单移除 `103:34`，数据库删除该条（无其他字段），原建筑分类仍可打开它 |
| 重新加入 | 通过；从建筑分类重新打开 `103:34` 后，`firstAccessUtc` 更新到之后时间，Visited 排序变为 201:1 → 103:34 |
| 显示范围过滤 | 通过；只当前星球时 Visited 由 2 项变 1 项，数据库仍保留 2 条；关闭并重开、切回全部星球后恢复 |
| 空箱处理 | 通过；打开空的战场分析基站 `101:1` 并记录；`ShowEmptyBoxes=false` 时“空箱”页签隐藏，但 Visited 仍显示该空箱 |
| 缺失清理 | 通过；手动加入不存在键 `999999:999999`（含名称/历史缓存）后，打开面板被删除；`.bak` 仍保留旧版本 |
| 损坏恢复 | 通过；损坏主文件被保留为 `.corrupt-20261217125932789`，从 `.bak` 恢复，主文件恢复为 3 条有效记录 |
| 名称/历史字段保留 | 通过；手动给 `201:1` 注入名称和列表，移出访问记录后记录保留这些字段，仅移除 `firstAccessUtc` |
| 右键菜单 Esc | 通过；Esc 只关闭右键菜单，面板保持打开且不暂停游戏 |
| 空闲不写库 | 通过；面板打开 6 秒内数据库修改时间保持不变 |
| 退出不写库 | 通过；关闭面板后退出游戏，数据库 SHA-256 与修改时间不变 |
| 每存档隔离 | 通过；载入 `20251124-1` 后新建空 `20251124-1.json`，其 Visited 为空；`20261215.json` 未受影响 |
| 保存备份 | 通过；发生覆盖写入时生成/更新 `20261215.json.bak`；未残留 `.tmp` |
| 最终日志 | 未发现来自本 mod 的未处理异常 |

测试截图：

- `C:\Users\77140\.dsh\cyberpunk2077\dsp\quickrs-stage3-visited-empty.png`
- `C:\Users\77140\.dsh\cyberpunk2077\dsp\quickrs-stage3-visited-one.png`
- `C:\Users\77140\.dsh\cyberpunk2077\dsp\quickrs-stage3-visited-two.png`
- `C:\Users\77140\.dsh\cyberpunk2077\dsp\quickrs-stage3-visited-current.png`
- `C:\Users\77140\.dsh\cyberpunk2077\dsp\quickrs-stage3-context-menu-fixed.png`
- `C:\Users\77140\.dsh\cyberpunk2077\dsp\quickrs-stage3-remove-success.png`
- `C:\Users\77140\.dsh\cyberpunk2077\dsp\quickrs-stage3-readd-order.png`
- `C:\Users\77140\.dsh\cyberpunk2077\dsp\quickrs-stage3-open-empty.png`
- `C:\Users\77140\.dsh\cyberpunk2077\dsp\quickrs-stage3-cleanup-showemptyfalse.png`
- `C:\Users\77140\.dsh\cyberpunk2077\dsp\quickrs-stage3-recovered.png`
- `C:\Users\77140\.dsh\cyberpunk2077\dsp\quickrs-stage3-menu-esc.png`
- `C:\Users\77140\.dsh\cyberpunk2077\dsp\quickrs-stage3-name-preserved-removal.png`
- `C:\Users\77140\.dsh\cyberpunk2077\dsp\quickrs-stage3-other-save-visited.png`

数据库测试副本保存在：

`C:\Users\77140\.dsh\cyberpunk2077\dsp\quickrs-stage3-artifacts\`

其中包括 `db-3records`、`db-before-corruption-test`、`db-name-preserved-state` 和最终测试状态。

## 3. 测试数据保护

- 阶段 3 测试前备份：`C:\Users\77140\.dsh\cyberpunk2077\dsp\backup-20261217-2038-before-quickrs-stage3-test\`
- 测试结束后已恢复测试前的 `Save\` 和新 mod 配置。
- 新 mod 的数据库目录原先不存在；测试数据库已移到 `quickrs-stage3-artifacts\`，并从游戏配置目录移除，因此用户下次打开面板会从新的空数据库开始。
- 测试期间产生的存档副本保留为 `Save.quickrs-stage3-posttest` 等，未删除。
- 原 [RemoteStorage] 插件及其配置未改动，仍安装并启用。

## 4. 尚未实现（按计划属于后续阶段）

- 阶段 4：
  - 名称输入界面与保存/取消语义；
  - 悬浮名称与物料列表；
  - 当前/历史列表的完整写入、截断、前缀与五个内容更新触发；
  - 本阶段已经预留并验证了 `customName`、`lastNonEmptyItemIds` 的加载/保存/保留逻辑，但不会在 UI 自动刷新时更新内容列表，也不会自动建立非空内容记录。
- 阶段 5：右键定位菜单与目的地标记。
- 阶段 6：最终回归、发布、卸载原 mod 与 Git 推送。

## 5. 测试限制

- 未直接制造“扫描不完整”的失败场景；代码路径在任一工厂/仓储读取失败时返回不完整并跳过本次删除。
- 未用普通游戏内方式打开箱子来反证“不记录访问”；当前只有本 mod 的 `OpenBox` 调用 `MarkOpened`，扫描与 UI 自动刷新不写访问记录。
- 未人工模拟其他星球工厂未加载的存档状态；缺失清理的全量键扫描独立于 UI 显示范围，且完整扫描才会删除。
- 未验证主文件缺失但 `.bak` 仍存在的恢复路径；当前设计在“主文件损坏”时恢复备份，在“主文件不存在”时按新数据库处理。
- 名称/历史字段的保留是手动向数据库注入数据后验证的；阶段 4 实现输入界面后会再测用户操作路径。
- 本次界面只增加 Visited 页签和仅在该页签出现的“移出访问记录”菜单；其他页签右键当前不打开设备，也不会显示菜单。

## 6. 当前待用户确认

1. 是否接受阶段 3 范围与实现；
2. 是否继续阶段 4（自定义名称、悬浮提示、上次非空物料列表和五个内容更新触发）；
3. 是否继续保留原 [RemoteStorage] 与新测试版同时安装，直到最终阶段。

[RemoteStorage]: https://thunderstore.io/c/dyson-sphere-program/p/privat_mod/RemoteStorage/
[RemoteStorage 1.7.0]: https://thunderstore.io/c/dyson-sphere-program/p/privat_mod/RemoteStorage/
