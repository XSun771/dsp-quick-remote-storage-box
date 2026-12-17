# Thunderstore 发布说明 / Upload guide

本文件是给 **Quick Remote Storage Box** 的 Thunderstore 首次发布准备的填写说明，不会打进上传 zip。

参考规则（2026-12-17 查阅）：

- [Creating a Package](https://wiki.thunderstore.io/mods/creating-a-package.md)
- [Your First Upload](https://wiki.thunderstore.io/mods/your-first-upload.md)
- [Packaging Your Mods](https://wiki.thunderstore.io/mods/packaging-your-mods.md)
- [Global Rules](https://wiki.thunderstore.io/moderation/global-rules.md)
- [Dyson Sphere Program community](https://thunderstore.io/c/dyson-sphere-program/)
- [BepInEx by xiaoye97](https://thunderstore.io/c/dyson-sphere-program/p/xiaoye97/BepInEx/)

## 1. 发布前必须准备

1. 登录 Thunderstore 并创建一个 Team。Team 名会成为包身份的一部分，**创建后不能修改**。
   - 推荐使用 `XSun771`（与 GitHub 一致）。
   - 如果该 Team 名不可用，换成你的稳定 Team 名；README 里的 GitHub 地址不受影响。
2. 在 Thunderstore 上检查是否已有同名包 `Quick_Remote_Storage_Box`。第一次上传后包名也不能修改。
3. 确认没有把旧 RemoteStorage 的文件/二进制放进本包。本包是独立实现，不加载也不分发旧 mod。

## 2. 包身份（manifest.json）

文件：`thunderstore/manifest.json`

| 字段 | 值 |
| --- | --- |
| `name` | `Quick_Remote_Storage_Box` |
| `version_number` | `1.0.0` |
| `website_url` | `https://github.com/XSun771/dsp-quick-remote-storage-box` |
| `description` | `Open storage boxes on any planet, track visited devices, view material history, name and locate devices, and collect ground drops. Independent RemoteStorage 1.7.0 reimplementation with new features.` |
| `dependencies` | `["xiaoye97-BepInEx-5.4.17"]` |

说明：

- Thunderstore 包名只允许字母、数字和下划线；下划线在多数界面中会显示为空格。因此 `Quick_Remote_Storage_Box` 会显示为 **Quick Remote Storage Box**。
- `description` 共 198 个字符，低于 250 字符上限。
- 依赖是 DSP 社区当前的标准 BepInEx 包 `xiaoye97-BepInEx-5.4.17`；它的下载和依赖安装由 Thunderstore 自动处理。旧 RemoteStorage 1.7.0 的 Thunderstore 包也声明了同一依赖。
- 若你决定换 Team，包 URL 和依赖字符串会相应变化；包名本身不需要改。预期包页（Team = XSun771）：
  `https://thunderstore.io/c/dyson-sphere-program/p/XSun771/Quick_Remote_Storage_Box/`
- 其他作者引用本包的依赖字符串会是：
  `XSun771-Quick_Remote_Storage_Box-1.0.0`

## 3. 上传页逐项填写

打开 <https://thunderstore.io/package/create/>：

| 上传页字段 | 建议值 |
| --- | --- |
| Upload file | `dist\Quick_Remote_Storage_Box-1.0.0.zip`（由本仓库 Thunderstore 构建脚本生成；**不要上传 GitHub 普通发布包**） |
| Team | `XSun771`（或你在第 1 步创建的 Team） |
| Communities | **Dyson Sphere Program** |
| Categories | **Storage**、**Quality of Life**；如果上传页提供 **AI Generated**，一并选择 |
| Contains NSFW content | **No** |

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

## 4. 不要与旧 RemoteStorage 同时启用

旧 RemoteStorage 1.7.0 也存在于 DSP 社区，且默认热键也是 F9。两者同时启用会打开两个储物箱面板，并可能互相造成界面/输入干扰。

- 安装本包后，请禁用或卸载旧 RemoteStorage。
- 本包不把旧 RemoteStorage 声明为依赖，也不分发它的任何文件。
- 本包是独立重写，不是 privat_mod 的 RemoteStorage 官方更新。

## 5. 包内容与构建

在仓库根目录运行：

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\thunderstore\build.ps1
```

生成：

```text
dist\Quick_Remote_Storage_Box-1.0.0.zip
```

包根目录（不能多套一层文件夹）：

```text
manifest.json
icon.png
README.md
CHANGELOG.md
LICENSE
THIRD-PARTY-NOTICES.md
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
2. 使用 **Settings / Import local mod** 导入 `dist\Quick_Remote_Storage_Box-1.0.0.zip`。
3. 确认 BepInEx 依赖已自动安装；如果管理器没有自动处理本地导入的依赖，先在社区中安装 `xiaoye97-BepInEx`。
4. 启动游戏，确认：
   - BepInEx 日志出现 `Quick Remote Storage Box`，且没有本 mod 的异常；
   - F9 能打开面板；
   - 三个基础功能可用：储物箱分类、原生窗口、掉落物页；
   - Visited 默认页签、重命名、定位、右键菜单可打开；
   - 退出游戏后没有未保存草稿写入。
5. 测试完成后可删除这个干净 profile。

### BepInEx 版本提醒

- 本 mod 的 v1.0.0 实机验证环境是 **BepInEx 5.4.23.3**。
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

README 使用 GitHub raw URL 引用它们，因此需要先把这些图片和 README 一起推送到 `main` 分支。若修改截图，保持这两个文件名或同步更新 README URL。Thunderstore 页面也可以在上传后直接编辑 README，无需重新发布版本。

## 9. 更新版本

第一次上传成功后，后续更新：

1. 把 `src/Plugin.cs`、`src/Properties/AssemblyInfo.cs`、`thunderstore/manifest.json` 的版本调成同一个更高版本（例如 `1.0.1`）；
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
