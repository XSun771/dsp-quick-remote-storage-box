# Thunderstore 发布与更新说明 / Upload & update guide

本文件记录 **Quick Remote Storage Box** 的 Thunderstore 首次发布和后续更新，不会打进上传 zip。

> **2026-12-18 状态**：线上最新版本上次检查为 `XSun771/Quick_Remote_Storage_Box` **v1.0.0**；本仓库已准备 **v1.0.1**（仅版本号、文档和 manifest 变更），用于更新 manifest 简短描述与 zip 内文档。线上 README 可在包页面直接编辑，或随 1.0.1 一并更新；线上分类上次检查只看到 `Storage`。

参考规则（2026-12-17 查阅）：

- [Creating a Package](https://wiki.thunderstore.io/mods/creating-a-package.md)
- [Your First Upload](https://wiki.thunderstore.io/mods/your-first-upload.md)
- [Packaging Your Mods](https://wiki.thunderstore.io/mods/packaging-your-mods.md)
- [Global Rules](https://wiki.thunderstore.io/moderation/global-rules.md)
- [Dyson Sphere Program community](https://thunderstore.io/c/dyson-sphere-program/)
- [BepInEx by xiaoye97](https://thunderstore.io/c/dyson-sphere-program/p/xiaoye97/BepInEx/)

## 1. 首次发布准备（已完成）

1. 登录 Thunderstore 并创建一个 Team。Team 名会成为包身份的一部分，**创建后不能修改**。
   - 已发布 Team：`XSun771`。
2. 在 Thunderstore 上检查是否已有同名包 `Quick_Remote_Storage_Box`。第一次上传后包名也不能修改。
3. 确认没有把旧 [RemoteStorage] 的文件/二进制放进本包。本包是独立实现，不加载也不分发旧 mod。

## 1.1 已发布版本的文档、分类与内容更新

**不发布新版本即可修改**：

1. 登录 <https://thunderstore.io/c/dyson-sphere-program/p/XSun771/Quick_Remote_Storage_Box/> 并打开 **Manage Package**。
2. 使用 **Edit README** 粘贴本仓库的 `thunderstore/README.md`；使用 **Edit CHANGELOG** 粘贴 `thunderstore/CHANGELOG.md`。
3. 在包设置里检查分类；如需增加 **Quality of Life**，在 **Edit categories** 中勾选。
4. 在包设置里确认 NSFW 为 **No**。

**必须发布新版本才能修改**：

- manifest 中的简短描述（包页标题下的那段说明）；
- zip 内的 README、CHANGELOG、LICENSE、ACKNOWLEDGEMENTS、DLL 等文件。

当前线上版本是 **1.0.0**，本仓库已经准备 **1.0.1**。仅更新页面上的 README/CHANGELOG/分类不需要新版本；如果要让 manifest 简短描述和下载 zip 内的文档也更新，请上传 1.0.1。不要在 1.0.0 上重复上传新 zip。

## 2. 包身份（manifest.json）

文件：`thunderstore/manifest.json`

| 字段 | 值 |
| --- | --- |
| `name` | `Quick_Remote_Storage_Box` |
| `version_number` | `1.0.1` |
| `website_url` | `https://github.com/XSun771/dsp-quick-remote-storage-box` |
| `description` | `RemoteStorage 1.7.0-inspired UI: open boxes anywhere, visited list strictly by first-open time, names, locate, history, drops; early-game titanium hauls easier. / 远程储物箱，灵感来自 RemoteStorage 1.7.0；任意星球开箱，访问列表严格按首次打开时间排序，可起名、定位，含物料历史与掉落，方便早期运钛。` |
| `dependencies` | `["xiaoye97-BepInEx-5.4.17"]` |

说明：

- Thunderstore 包名只允许字母、数字和下划线；下划线在多数界面中会显示为空格。因此 `Quick_Remote_Storage_Box` 会显示为 **Quick Remote Storage Box**。
- `description` 共 240 个字符，低于 250 字符上限；1.0.1 已加入中文与早期运钛卖点。
- 依赖是 DSP 社区当前的标准 BepInEx 包 `xiaoye97-BepInEx-5.4.17`；它的下载和依赖安装由 Thunderstore 自动处理。旧 [RemoteStorage 1.7.0] 的 Thunderstore 包也声明了同一依赖。
- README 与 `ACKNOWLEDGEMENTS.md` 只鸣谢 [RemoteStorage 1.7.0] 提供的灵感和 UI，并链接其发布页；本项目不对原项目的许可证作陈述。
- 若你决定换 Team，包 URL 和依赖字符串会相应变化；包名本身不需要改。预期包页（Team = XSun771）：
  `https://thunderstore.io/c/dyson-sphere-program/p/XSun771/Quick_Remote_Storage_Box/`
- 其他作者引用本包的依赖字符串会是：
  `XSun771-Quick_Remote_Storage_Box-1.0.1`

## 3. 新版本上传页字段

本仓库已准备 **1.0.1**；以下是上传 1.0.1 时的字段参考。打开 <https://thunderstore.io/package/create/> 或在现有包页选择上传新版本：

| 上传页字段 | 值 |
| --- | --- |
| Upload file | `dist\Quick_Remote_Storage_Box-1.0.1.zip`（运行 `.\thunderstore\build.ps1` 生成）；**不要上传 1.0.0 的旧 zip 或 GitHub 普通发布包** |
| Team | `XSun771`（已发布 Team，创建后不能修改） |
| Communities | **Dyson Sphere Program**（已发布社区） |
| Categories | **Storage**、**Quality of Life**；如果上传页提供 **AI Generated**，一并选择 |
| Contains NSFW content | **No** |

1.0.1 的 manifest description（240 字符）为：

`RemoteStorage 1.7.0-inspired UI: open boxes anywhere, visited list strictly by first-open time, names, locate, history, drops; early-game titanium hauls easier. / 远程储物箱，灵感来自 RemoteStorage 1.7.0；任意星球开箱，访问列表严格按首次打开时间排序，可起名、定位，含物料历史与掉落，方便早期运钛。`

### 分类建议

当前 DSP 社区公开分类包含 `Storage`、`Quality of Life`、`Logistics` 等；本项目的主要功能是储物箱浏览，并增加了访问记录、名称、物料历史和定位，所以推荐：

- `Storage`（主分类）
- `Quality of Life`（辅助）
- 不建议选 `Cheats`、`Libraries`、`Nebula Compatible` 或 `Logistics`：本 mod 不实现这些分类的主要功能，也没有测试 Nebula。

### AI Generated

Thunderstore Global Rules 要求：如果社区提供 `AI Generated` 分类，AI 生成的代码/素材应选中该分类。

- 本项目代码和文档在 AI 协助下完成，游戏内验证由本机测试流程完成。
- 当前 DSP 社区公开分类列表（2026-12-17）中**没有看到** `AI Generated` 分类；上传页若出现它，请按规则选择。
- 我在 `thunderstore/README.md` 末尾加入了 AI 协助开发说明；如你的判断或网站要求不同，可以在上传前删除或改写该说明。不要删除或改写真实的功能/限制说明。

## 4. 不要与旧 [RemoteStorage] 同时启用

旧 [RemoteStorage 1.7.0] 也存在于 DSP 社区，且默认热键也是 F9。两者同时启用会打开两个储物箱面板，并可能互相造成界面/输入干扰。

- 安装本包后，请禁用或卸载旧 [RemoteStorage]。
- 本包不把旧 [RemoteStorage] 声明为依赖，也不分发它的任何文件。
- 本包是独立项目，灵感来自 privat_mod 的 [RemoteStorage] 并对其 UI/实现有大量参考；不是 privat_mod 的官方更新。

## 5. 包内容与构建

在仓库根目录运行：

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\thunderstore\build.ps1
```

生成：

```text
dist\Quick_Remote_Storage_Box-1.0.1.zip
```

包根目录（不能多套一层文件夹）：

```text
manifest.json
icon.png
README.md
CHANGELOG.md
LICENSE
ACKNOWLEDGEMENTS.md
BepInEx\plugins\QuickRemoteStorageBox\QuickRemoteStorageBox.dll
```

不会包含：

- `docs/plans/`（开发/测试记录）
- `thunderstore/PUBLISHING.md`、`thunderstore/build.ps1`
- 临时测试辅助插件
- 截图文件（README 中的图片使用 GitHub 上的公开 URL）

`icon.png` 是精确的 256×256 PNG；构建脚本会检查名称、版本、描述长度、依赖格式、图标尺寸和插件版本一致性。

## 6. 上传前在 Thunderstore Mod Manager 中验证

Thunderstore 的首次上传指南要求：上传前用 **即将上传的 zip** 在干净 profile 中测试。

建议流程：

1. 打开 Thunderstore Mod Manager，为 Dyson Sphere Program 新建一个干净 profile。
2. 使用 **Settings / Import local mod** 导入 `dist\Quick_Remote_Storage_Box-1.0.1.zip`。
3. 确认 BepInEx 依赖已自动安装；如果管理器没有自动处理本地导入的依赖，先在社区中安装 `xiaoye97-BepInEx`。
4. 启动游戏，确认：
   - BepInEx 日志出现 `Quick Remote Storage Box`，且没有本 mod 的异常；
   - F9 能打开面板；
   - 三个基础功能可用：储物箱分类、原生窗口、掉落物页；
   - Visited 默认页签、重命名、定位、右键菜单可打开；
   - 退出游戏后没有未保存草稿写入。
5. 测试完成后可删除这个干净 profile。

### BepInEx 版本提醒

- v1.0.1 的代码逻辑与 1.0.0 相同，只改了版本号、文档和 manifest；此前的实机验证环境是 **BepInEx 5.4.23.3**。
- Thunderstore 的 DSP 标准依赖是 `xiaoye97-BepInEx-5.4.17`。本包源码使用 BepInEx 5 公共 API，并已用 5.4.17 的 BepInEx/Harmony 程序集做过编译检查；但 **没有在 TMM 的 5.4.17 干净 profile 中做完整实机启动测试**。
- 因此上传前请按上一节做一次 TMM 干净 profile 测试。如果启动/加载失败，优先确认 BepInEx 版本和日志；必要时可以再提供一个针对 5.4.17 编译的测试构建。

## 7. 上传后检查

上传成功后打开包页，检查：

- 图标正确显示，名称显示为 `Quick Remote Storage Box`；
- README 中的两张截图能加载；
- 描述、分类、NSFW 标记正确；
- Required 列表包含 `BepInEx 5.4.17`；
- “Install with App”按钮可触发 Thunderstore Mod Manager；
- 页面标题/链接为预期 URL。

## 8. 截图

README 中的两张截图来自本机最终回归，已放在仓库：

```text
docs/screenshots/visited-menu.png
docs/screenshots/custom-name.png
```

Thunderstore 的 `thunderstore/README.md` 使用 GitHub raw URL 引用它们；GitHub 根目录的 `README.md` 使用仓库相对路径引用它们。因此需要先把这些图片和相关 README 一起推送到 `main` 分支。若修改截图，保持这两个文件名或同步更新引用路径。Thunderstore 页面也可以在上传后直接编辑 README，无需重新发布版本。

## 9. 更新版本

第一次上传成功后，后续更新：

1. 把 `src/Plugin.cs`、`src/Properties/AssemblyInfo.cs`、`thunderstore/manifest.json` 的版本调成同一个更高版本（例如从 `1.0.1` 到 `1.0.2`）；
2. 更新 `thunderstore/CHANGELOG.md`（新版本放最上面）；
3. 运行 `build.ps1` 重新生成 DLL；
4. 运行 `thunderstore/build.ps1` 重新生成 Thunderstore zip；
5. 用 TMM 干净 profile 导入新 zip 测试；
6. 在 Thunderstore 的 Manage Package 页面上传新版本（不要新建第二个包）。

## 10. 参考链接

- [Thunderstore 包格式](https://wiki.thunderstore.io/mods/creating-a-package.md)
- [第一次上传](https://wiki.thunderstore.io/mods/your-first-upload.md)
- [BepInEx 游戏打包规则](https://wiki.thunderstore.io/mods/packaging-your-mods.md)
- [Thunderstore 全局规则](https://wiki.thunderstore.io/moderation/global-rules.md)
- [DSP 社区](https://thunderstore.io/c/dyson-sphere-program/)
- [xiaoye97/BepInEx](https://thunderstore.io/c/dyson-sphere-program/p/xiaoye97/BepInEx/)
- [原 RemoteStorage](https://thunderstore.io/c/dyson-sphere-program/p/privat_mod/RemoteStorage/)
- [上传入口](https://thunderstore.io/package/create/)

[RemoteStorage]: https://thunderstore.io/c/dyson-sphere-program/p/privat_mod/RemoteStorage/
[RemoteStorage 1.7.0]: https://thunderstore.io/c/dyson-sphere-program/p/privat_mod/RemoteStorage/
