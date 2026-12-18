# 小黑盒发帖稿

## 标题

【DSP Mod】远程储物箱增强：缓冲箱不再乱跳，仓库能起名、能定位

备选标题：被缓冲箱移位和找仓库折磨后，我做了个 DSP 远程储物箱 Mod

## 配图顺序

1. `01-cover.png` — 封面
2. `02-visited.png` — Visited 页签和右键菜单
3. `03-custom-name.png` — 自定义名称界面
4. `04-locate.png` — 同星球定位后的游戏原生目的地标记

## 正文

玩戴森球计划的时候，远程储物箱有三个问题一直让我很难受：

1. 用一个箱子做缓冲时，它会在“有 1 个物品”和“空”之间来回切换。分类页签里的格子跟着反复出现/消失，后面的箱子也会移位，经常点错。
2. 远程访问的箱子多了以后，找我当作物料仓库的箱子很麻烦；起名之后，也好分辨哪些箱子是之后要用来取物的。
3. 设定用来取物的箱子找不到时，排查问题最花时间的是确认它在哪里。

所以我做了 Quick Remote Storage Box。它受到 RemoteStorage 1.7.0 的启发，制作过程中参考了它的 UI 和实现；在保留远程开箱、原生储物箱窗口和掉落物汇总的同时，主要加了三个功能：

• 访问记录（Visited）：固定为第一页签，只记录通过这个 mod 打开过的设备，严格按首次被点开的时间排序。打开过的缓冲箱即使暂时为空，也会留在原来的顺序位置，不受内容变化影响；用缓冲箱时切到这个页签就不容易被移位误导。
• 自定义名称：右键重命名，支持 30 个文本元素。给物料仓库和之后要取物的箱子起个名字，一眼就能分辨。
• 定位：右键定位。同星球会生成游戏原生目的地标记并关闭面板；其他星球或太空会显示“请前往 <星系> - <星球>”的提示。

还有一个初期很实用的好处：不用每次都当“托钛天王”。先在母星摆好接收钛矿的储物箱，飞到异星后直接远程打开母星的箱子，把采到的钛矿存回去；人可以留在异星继续采，钛矿则不断回到母星仓库，省下为了卸货反复飞回母星的时间。这是远程存取，不是自动采集或自动运输。

另外还保留了空箱的“（之前）”物料历史、每存档独立的名称/访问记录，以及中英文界面。

安装：
• Thunderstore 页面：https://thunderstore.io/c/dyson-sphere-program/p/XSun771/Quick_Remote_Storage_Box/
• 也可以在 Thunderstore Mod Manager 里搜索 Quick Remote Storage Box；BepInEx 5 依赖会自动安装。
• 默认热键 F9。
• 注意：不要和旧的 RemoteStorage 同时启用；两者默认热键可能冲突。

当前版本：1.0.1
测试环境：DSP 0.10.35.29659 / BepInEx 5

感谢 RemoteStorage 1.7.0 的作者 privat_mod 提供的灵感和 UI：
https://thunderstore.io/c/dyson-sphere-program/p/privat_mod/RemoteStorage/

GitHub（源码与问题反馈）：
https://github.com/XSun771/dsp-quick-remote-storage-box

如果这个 mod 也解决了你的痛点，欢迎在 Thunderstore 点个赞，或者在 GitHub 提问题和建议。详细配置与已知限制见 GitHub README。

说明：代码和文档在 AI 协助下完成，功能已在游戏内验证。

#戴森球计划 #DSP #Thunderstore #游戏Mod
