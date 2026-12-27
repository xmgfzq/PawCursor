<div align="center">

# PawCursor 2.2

**看台区、摇滚区，还有工位区的WMLS，你们好吗？💙**

把猫咪、小熊猫、卜卜和五球请到你的 Mac 桌面。鼠标一动，今天的加场就开始了。

**本分支是 macOS 黄五一版**：基于上游 2.2.0，加入同款黄五一（第 15 位伙伴），首次启动默认 **黄五一 + 小号**。Linux / Ubuntu 26.04 黄五一版也已发布：[Linux Release](https://github.com/xmgfzq/PawCursor/releases/tag/v2.2.0-huangwuyi-linux) · [Linux 说明](https://github.com/xmgfzq/PawCursor/blob/feature/linux/linux/README.md)。Windows 黄五一版见 [main 分支](https://github.com/xmgfzq/PawCursor/tree/main)。

**简体中文** · [繁體中文](README.zh-Hant.md) · [English](README.en.md)

**[macOS DMG](https://github.com/xmgfzq/PawCursor/releases/download/v2.2.0-huangwuyi/PawCursor-2.2.0-macOS-Universal.dmg) · [macOS ZIP](https://github.com/xmgfzq/PawCursor/releases/download/v2.2.0-huangwuyi/PawCursor-2.2.0-macOS-Universal.zip) · [Mac 安装说明](macos/README.md) · [Linux DEB（Ubuntu 26.04 x64）](https://github.com/xmgfzq/PawCursor/releases/download/v2.2.0-huangwuyi-linux/pawcursor_2.2.0_amd64.deb) · [Linux 说明](https://github.com/xmgfzq/PawCursor/blob/feature/linux/linux/README.md) · [Windows 黄五一版（基于 1.5.4）](https://github.com/xmgfzq/PawCursor/releases/tag/v1.5.4-huangwuyi)**

[下载与版本](https://github.com/xmgfzq/PawCursor/releases) · [看控制台](docs/mac-huang-wuyi.png) · [反馈与建议](https://github.com/xmgfzq/PawCursor/issues)

<img src="docs/front-row.gif" width="1280" alt="五球跟着鼠标从兽球到石球接力跳，再反向跳回来，最后一起比心。"/>

<sub>动作来自 PawCursor。蓝色荧光海仅用于演示，你的桌面会保留原来的背景。</sub>

</div>

## 2.2 · 工位区，给鼠标留个座

拖选文字时，小猫会在旁边等你。松开鼠标，往远处一甩再停住，它就有机会追上来扑一下。想逗逗它？试试绕着小猫的身体画一圈。

- **[选陪伴方式](docs/studio-mode.png)**　在「伙伴」页底部点当前模式。猫咪、小熊猫、卜卜、五球和双宠都能选「智能陪伴」「贴身互动」，也能待在固定位置。
- **[调跟随距离](docs/studio-smart.png)**　在「设置」里选「近一点」「适中」或「多留空间」。智能陪伴下，轻点松开才拍爪，滚动时翻一圈。飞扑途中点一下，落地后还会补拍。
- **就近找空白**　这项实验功能默认关闭。开启后，Windows、macOS 和 Linux X11 会在指针停稳时按需读取附近一小块画面的颜色，每秒最多一次。只在本机分析，不存图、不上传。Mac 需要屏幕录制权限。Wayland 和 XWayland 不取色。

[小熊猫和凯米尔色缅因的 8 秒动图](docs/new-friends.gif) · [14 位伙伴图鉴](docs/coats.png)

## 第一次入场

**macOS 14 及以上** · Apple 芯片与 Intel 通用 · 离线运行

打开 [DMG](https://github.com/miniongk/PawCursor/releases/download/v2.2.0/PawCursor-2.2.0-macOS-Universal.dmg)，将 PawCursor 拖进“应用程序”。按 <kbd>⌥</kbd> + <kbd>P</kbd> 或点菜单栏爪印打开控制台，按住 <kbd>⌥</kbd> 点按可以代替中键。

Mac 版使用临时签名，尚未经过 Apple 公证。首次打开前请看[安装说明和控制台预览](macos/README.md)。

**Linux** · x64 和 ARM64 · 离线运行

- x64（`x86_64`）　[DEB](https://github.com/miniongk/PawCursor/releases/download/v2.2.0/pawcursor_2.2.0_amd64.deb) · [tar.gz](https://github.com/miniongk/PawCursor/releases/download/v2.2.0/PawCursor-2.2.0-Linux-x64.tar.gz) · [RPM](https://github.com/miniongk/PawCursor/releases/download/v2.2.0/pawcursor-2.2.0-1.x86_64.rpm)
- ARM64（`aarch64`）　[DEB](https://github.com/miniongk/PawCursor/releases/download/v2.2.0/pawcursor_2.2.0_arm64.deb) · [tar.gz](https://github.com/miniongk/PawCursor/releases/download/v2.2.0/PawCursor-2.2.0-Linux-arm64.tar.gz) · [RPM](https://github.com/miniongk/PawCursor/releases/download/v2.2.0/pawcursor-2.2.0-1.aarch64.rpm)

打开 PawCursor，选好伙伴后点「换到桌面」。再次启动程序即可打开控制台。X11 支持全桌面跟随和点击穿透。Wayland 可用互动小窗，兼容的桌面还能显示透明浮层，跨应用跟随需要桌面支持。[安装与扩展说明](linux/README.md) · [Linux 控制台预览](docs/linux-studio.png)

**Windows 10/11 x64** · 单文件 · 离线运行

1. 在 [Releases](https://github.com/miniongk/PawCursor/releases) 里选择标有 **2.2** 的 Windows x64 压缩包。**1.x** 是小猫独立版。
2. 解压后双击 `PawCursor.exe`，无需安装。按 <kbd>Alt</kbd> + <kbd>P</kbd> 可以随时打开或收起控制台。
3. 点「伙伴」里的卡片，在左侧试一试。喜欢就按 <kbd>Enter</kbd> 或点「换到桌面」，想保留原来的伙伴就按 <kbd>Esc</kbd>。

在桌面上，点击会穿过伙伴，传给下方的窗口。想放心试动作，留在控制台的预览区就好。

## 五球同台，来一波人浪

在控制台选 **[伙伴 → 五球 → 五球同台](docs/studio-five.png)**，把鼠标移到左侧预览区。

- **右边的朋友！** 在预览区右半边按一下中键，兽球起跳，冠球、信球、玛球、石球依次跟上。
- **安可！** 等石球落地，换到左半边再按一下中键。这次，换石球带头。
- **全场一起！** 点一下右键，五颗球一起比心。

中键就是把滚轮按下去。要是顺手滚了一下……它们就真的滚了一圈。用触控板也能玩，点「动作 → 波浪」就好。

## 今天谁陪你

<div align="center">

<img src="docs/desktop-tour.gif" width="1240" alt="三花追上鼠标，飞扑后双爪拍下。打开控制台试试卜卜应援和五球翻滚，换到桌面看双宠追逐、越头跳和比心，最后切回三花。"/>

<sub>右上角会提示用到的按键。留意双宠折返的那一刻，卜卜会从小猫头顶跳过去。</sub>

</div>

| 伙伴 | 可以试试 |
| --- | --- |
| **[猫咪与小熊猫](docs/studio-cat.png)**<br>[13 只猫和 1 只小熊猫](docs/coats.png) | 左键拍左爪，右键拍右爪，中键双爪一起拍。把鼠标移到头顶轻轻摸一摸，听它打呼噜。 |
| **[卜卜](docs/studio-bubu.png)**<br>23 款造型 | 选经典橙卜，点左键看它落地时露出小牙。按中键应援，看看「哇卜卜」的星星眼。 |
| **[五球](docs/studio-five.png)**<br>15 + 1 | 从 15 款单体里挑一颗，或让五颗一起守在屏幕角落。按下中键，单颗会应援，整队会接力跳。 |
| **[双宠](docs/studio-duo.png)**<br>固定搭档 | 这一对是暹罗猫和经典橙卜。点「追逐」，卜卜先跳，小猫追。右键点一下，卜卜比心，小猫歪头。 |

<details>
<summary><b>Windows · 看看控制台，学会固定位置、换回上一位和逗猫</b></summary>

![PawCursor Studio 的双宠预览，左侧试动作，右侧可选追逐和并排休息](docs/studio-duo.png)

- **固定位置**　所有伙伴都能停在四角。想自己选位置，打开控制台，把鼠标移到目标点，先别点击。按 <kbd>F2</kbd> 取点，再按 <kbd>Enter</kbd> 确认。
- **切回上一位**　右击系统托盘图标，选「切回」。打开控制台时，桌面伙伴会暂时收起，互动只发生在左侧预览里。
- **逗猫**　选中一只猫咪或小熊猫后，去「指针」换上小鱼干、毛线球或激光红点。想看洗脸、踩奶、飞扑和三连拍，去「动作」点一下就能预览。
- **暂停或退出**　默认按 <kbd>Alt</kbd> + <kbd>Shift</kbd> + <kbd>P</kbd> 暂停或继续。可在「设置 → 专注与快捷键」修改快捷键或减少动作。右击托盘图标选「退出 PawCursor」可完全退出。

</details>

<details>
<summary><b>Windows · 声音、截图、语言和旧版设置</b></summary>

- **听不到声音？** 点预览区右上角的[音量数字](docs/studio-volume.png)。猫咪和小熊猫共用一份音量，卜卜、五球和双宠各记一份。先看看当前组的音量，再检查「全部静音」、暂停状态和 Windows 音量合成器。公仔打盹时本来就很安静。
- **开会时**　可以开启「截图 / 录屏时隐藏伙伴」。它只作用于桌面伙伴和轨迹，效果取决于 Windows 版本和录屏工具。分享屏幕前建议先试录。
- **偏好设置**　伙伴、体型和位置要确认才更换。音量、指针和语言即时生效。界面支持简体中文、繁體中文、English、日本語和 한국어。
- **从旧版过来**　先从系统托盘退出正在运行的 PawCursor，再打开新版。正式版沿用 `%LOCALAPPDATA%\PawCursorFusion` 中的偏好设置。体验版的独立设置不会覆盖它。

</details>

## 灵感与致谢

PawCursor 的起点，是 [Bitan 的 Cat Cursor](https://www.catcursor.space/) 里那只会追着光标跑的小猫。后来，我们独立绘制了小猫，写了自己的动作系统，又做了逗猫指针、控制台和双宠追逐。两款产品如今在外观、动作和玩法上已有很大差异，我们依然感谢 Bitan 最初带来的灵感。喜欢那只小猫的话，欢迎[去官网购买 Cat Cursor，支持原作者](https://www.catcursor.space/)。

这是送给五月天歌迷的非官方作品。PawCursor 的程序代码采用 [MIT 许可](LICENSE)。卜卜、五球的角色形象、图鉴、标识及衍生图像不在这份代码许可内。

<details>
<summary><b>在 Windows 上构建和自测</b></summary>

在包含 `assets` 和 `sounds` 的完整源码根目录中打开 64 位 PowerShell。构建使用 Windows 自带的 .NET Framework 4.x 编译器。

```powershell
.\build.ps1 -Test
.\checks.ps1
```

第一条命令生成 `bin\PawCursor.exe` 并运行回归测试。第二条检查互动、音效、界面布局和双宠追逐。测试不会移动你的鼠标或播放测试音效。

</details>

<details>
<summary><b>支持 PawCursor，也给仓鼠咪咪加个餐</b></summary>

喜欢这个小项目，欢迎给仓库点颗 Star。也可以用下面的赞赏码支持开发，给家里的仓鼠咪咪添点零食。谢谢你！

| 微信赞赏 | 支付宝 |
| :---: | :---: |
| <img src="docs/sponsor_wechat.png" alt="微信赞赏码" width="180"/> | <img src="docs/sponsor_alipay.jpg" alt="支付宝赞赏码" width="180"/> |

</details>

---

**五迷老师，散场有捡到彩带吗？[今天的票根](docs/ticket.png)给你留好了。💙**

[![暹罗猫和哇卜卜的桌面场纪念票根。工位区 03 排 29 号，Alt + P 随时入场。下次见，还是这个老位子。](docs/ticket.png)](docs/ticket.png)
