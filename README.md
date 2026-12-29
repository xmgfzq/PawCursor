> **Windows 1.8.0 本地测试版（未发布 GitHub，等用户确认）**：新增第 5 个页签「小衣橱」——给黄五一穿戴小领带（森林绿灯芯绒披肩 + 红绿菱格领带 + 红绒球）/ 小围巾（酒红针织绕颈圈 + 加宽方尾 + 大绒球）/ 圣诞帽（完整包耳的一体红针织尖帽兜 + 加厚白绒框口 + 白绒球）；领带与围巾不能同时戴，圣诞帽可自由搭配；并修复左右朝向待机时坐下又立刻站起的循环。本轮只调整饰品与图标，猫本体未改。当前仅本机测试，未推送/未发布；GitHub 最新 Release 仍是 v1.7.0。详见 [LOCAL_CHANGES.md](LOCAL_CHANGES.md) 的 1.8.0 节。

> **Windows 1.7.0 正式版（v1.7.0-huangwuyi）**：在 1.5.4 定制版基础上加入 2.2 的互动陪伴（智能陪伴 / 贴身互动 / 靠边休息、跟随距离、拖选侧跳推毛线、松手拍爪、飞扑/贴近三圈转晕、F2/3 秒取点、减少动作、全屏自动收起、暂停快捷键）；隐藏光标与全屏自动收起都改为跑出/跑回过渡；“互动”和“音效设置”合并为 4 个页签之一，控制台保持 732×520，设置页按使用目的重排为一张面板三个分区（陪伴方式 / 行为与隐私 / 声音与界面）；贴身模式拖选会腾空跳到拖动方向垂直的一侧平行推毛线（靠边自动换边、无站立前后摇）、短距离即跟、绕圈会跟、连续滚轮保持滚动状态并周期腾空跳跃；新增**安静更新**：打开控制台时静默检查一次，标题栏只显示一行低对比灰色小字（无红点/角标/弹窗/系统通知），点击即可下载、校验 SHA-256 并自动重启更新。保留 21 动作图鉴、描边、截图隐身、开机自启与 15 种花色（含黄五一、德文×2）。**发布默认值**与作者日常配置一致，仅音量固定为 35%：全新安装默认黄五一小号、贴身互动、35% 音量、描边开、截图隐身开、开机自启开。详见 [LOCAL_CHANGES.md](LOCAL_CHANGES.md) 的 1.6 节。 [⬇️ 下载 v1.7.0-huangwuyi](https://github.com/xmgfzq/PawCursor/releases/tag/v1.7.0-huangwuyi)

> **macOS / Linux 黄五一版（基于 2.2）**：已发布 [macOS Universal DMG](https://github.com/xmgfzq/PawCursor/releases/tag/v2.2.0-huangwuyi) 与 [Linux / Ubuntu 26.04 版](https://github.com/xmgfzq/PawCursor/releases/tag/v2.2.0-huangwuyi-linux)，首次启动默认黄五一（小号）；界面和动作为 2.2 新版，与 Windows 1.6 的 1.5.4 定制引擎不同。详见 [Mac 安装说明](https://github.com/xmgfzq/PawCursor/blob/feature/macos/macos/README.md) 和 [Linux 安装说明](https://github.com/xmgfzq/PawCursor/blob/feature/linux/linux/README.md)。

> **黄五一**（基于 [miniongk/PawCursor](https://github.com/miniongk/PawCursor) v1.5.4）：新增描边开关、德文·纯黑 / 德文·左眼罩 / 黄五一三种花色，保留暖褐描边/接缝；黄五一采用当前已烘焙的外观（大黑眼罩、额斑、双鼻斑、宽白下颊、腹底黑斑、右前爪大斑、左右近爪点等，默认隐藏嘴巴）。系统指针隐藏时小猫会自然跑出屏幕、指针恢复后再跑回来；新增开机自启动开关。**动作预览一次展示全部 21 个动作/效果，并逐项标注真实触发方式**，难等的隐藏效果可以直接点按钮演示。详见 [LOCAL_CHANGES.md](LOCAL_CHANGES.md)。

<div align="center">

# 🐾 PawCursor

**一只住在你 Windows 桌面上的纯 C# 3D 实时小猫**  
离线单文件 · 零外部依赖 · 透明置顶 · 点击穿透 · 截图录屏自动隐身

**简体中文** · [English](README.en.md)

[![Release](https://img.shields.io/badge/Release-v1.7.0%20%E9%BB%84%E4%BA%94%E4%B8%80-E87A2E?style=for-the-badge)](https://github.com/xmgfzq/PawCursor/releases/latest)
[![Platform](https://img.shields.io/badge/Windows-10%20%2F%2011%20x64-0078D6?style=for-the-badge&logo=windows)](https://github.com/xmgfzq/PawCursor/releases/latest)
[![Runtime](https://img.shields.io/badge/Pure%20C%23-Zero%20Deps-512BD4?style=for-the-badge)](src/)
[![Languages](https://img.shields.io/badge/i18n-5%20Languages-2EA043?style=for-the-badge)](src/Locale.cs)
[![License](https://img.shields.io/badge/License-MIT-6E7681?style=for-the-badge)](LICENSE)

<br/>

**[⬇️ 直接下载 PawCursor.exe（黄五一，v1.7.0）](https://github.com/xmgfzq/PawCursor/releases/latest/download/PawCursor.exe)** &nbsp;·&nbsp; [📦 下载压缩包](https://github.com/xmgfzq/PawCursor/releases/latest/download/PawCursor-win-x64.zip) &nbsp;·&nbsp; [📦 历史版本](https://github.com/xmgfzq/PawCursor/releases) &nbsp;·&nbsp; [🐞 反馈建议](https://github.com/xmgfzq/PawCursor/issues)

<br/>

<img src="docs/actions.gif" alt="暹罗猫助跑飞扑，举起两只小爪拍向光标，随后歪头蹭手，再转身追过去" width="1200"/>

<sub>演示用 PawCursor 的动作模型编排。追跑时镜头跟随，坐下后机位固定。实际使用时，桌面画面保持不动。</sub>

</div>

## 灵感与致谢

PawCursor 的灵感来自 Bitan 创作的 **Cat Cursor**。第一次看到那只会追着光标跑、停下来又会打盹的小猫，我们也想把这份陪伴带到 Windows 桌面上。

一路做下来，PawCursor 有了自己的动作系统、15 种花色（含本版本新增的德文与黄五一）、逗猫玩具和 Studio 控制面板。两款产品在功能和交互体验上已经有了很大差异，我们依然非常感谢 Bitan 带来的最初灵感。

如果你也喜欢这个创意，欢迎[前往 Cat Cursor 官网购买原作，支持 Bitan](https://www.catcursor.space/)。

## 试试这样逗猫

把鼠标移远，看它从小跑加速到飞扑。等它坐下，再把指针移到头顶慢慢来回抚摸。点击左键、右键，或左右键几乎同时按下，可以分别看到左爪、右爪和双爪拍击。偶尔停一会儿，还能看到洗脸、踩奶或抬爪扑蝴蝶。**所有动作/效果和触发方式都列在 Studio → 动作预览里；难等的隐藏效果（抚摸呼噜、受惊小跳、挠耳朵、抓蝴蝶、抱毛线球、忙碌转圈）也可以直接点按钮演示。**

**v1.5.4** 调整了飞扑蓄力、抬爪拍击和转圈时的脚步。小猫打盹后会先伸个懒腰再起身。打开控制台试试“三连拍”，左爪、右爪、双爪会依次拍下。

---

## 🐱 15 种 3D 无缝毛绒花色

纯 C# 实时 3D 关节投影 + **多项式平滑深度融合（Smooth-Max）**，彻底消除肩部与大腿根折痕，毛纹跨肩臀自然延续，转身、翻滚、抬爪绝不穿模、不脱色：

<div align="center">
  <img src="docs/coats.png" alt="12 种花色：黑猫、橘猫、白猫·灰心、三花、美短·银虎斑、狸花、暹罗猫、奶牛猫、布偶猫、英短蓝猫、金渐层、银渐层" width="900"/>
  <p><sub>图中为原版 12 种；本版本新增的德文·纯黑、德文·左眼罩与黄五一见 <a href="LOCAL_CHANGES.md">LOCAL_CHANGES.md</a>。</sub></p>
</div>

---

## 🎛️ PawCursor Studio 独立控制中心

告别粗糙的任务栏右键菜单！随时按全局快捷键 **`Alt + P`**（或 `Alt + 中键`、单击托盘猫头）即可呼出无边框圆角控制面板：

- 左侧内置 **60fps 真实 3D 互动舞台**，切花色、换指针、点预览、视线跟随实时可见
- 4 个页签：**外观花色**（15 种花色 + 体型）/ **鼠标指针**（激光红点·小鱼干·毛线球·逗猫羽毛·小老鼠·自定义导入）/ **动作预览**（21 项动作图鉴，逐项标注触发方式）/ **互动设置**（陪伴方式、跟随距离、固定位置、行为与隐私、音量、界面语言）
- 1.6 起控制台保持 **732×520**，互动设置按用途重排为「陪伴方式 / 行为与隐私 / 声音与界面」三个分区
- 原生自动适配 **Windows 浅色 / 深色主题** 与 **100% ~ 200% 多屏高 DPI**

<div align="center">
  <img src="docs/studio.png" alt="PawCursor Studio 浅色中文与深色英文界面对比" width="900"/>
  <img src="docs/local-studio-actions.png" alt="动作图鉴：全部 21 个动作/效果及触发方式" width="900"/>
  <img src="docs/local-studio-settings.png" alt="1.6 互动设置：陪伴方式 / 行为与隐私 / 声音与界面" width="900"/>
</div>

---

## ✨ 核心亮点

| 维度 | 特性说明 |
| --- | --- |
| 🎨 **纯 C# 3D 引擎** | 单文件离线运行，无需 WebView2 或额外运行库；无缝毛绒融合 + 零拷贝亚毫秒渲染（0.88ms/帧）+ 3D 零透视毛线球 + 3D 小肉垫 |
| 🎯 **逗猫鼠标指针** | 一键将 Windows 主指针变为 **激光红点（可选动态红光尾迹）/ 小鱼干 / 毛线球 / 逗猫羽毛 / 小老鼠**，支持导入 `.cur/.ico/.png`；猫咪同步触发猎手/馋嘴联动反应，退出自动还原系统指针 |
| 👀 **真猫微表情** | **猎手瞳孔动态缩放**（放松竖椭圆 / 捕猎波霸大圆眼）、不规则自然眨眼与猫语“温柔慢眨眼”、双耳独立轻抖、二阶耳部弹簧 |
| 🏃 **液体猫动力学** | 连续 Walk → Trot → Gallop 步态混合、**“头先转 → 肩带转 → 腰跟上 → 尾甩舵”**波浪掉头、高速骤停前爪微刹、自然浮动停步距 |
| 🙈 **录屏截图自动隐身** | 基于 Windows 原生 `WDA_EXCLUDEFROMCAPTURE`，默认截图、录屏、会议投屏中自动隐身（本机桌面照常显示），Studio 内一键开关 |
| 🌐 **内置 5 国语言** | 原生支持 **简体中文、繁體中文、English、日本語、한국어**，自动匹配系统语言并在面板内即时切换 |

---

## 🔄 1.7 新增：安静更新（无红点）

- 只有**打开控制台时**才静默向 GitHub 查询一次（24 小时缓存）；不打开控制台、不后台常驻、不在启动时检查。
- 标题栏仅一行低对比灰色小字：`v1.7.0 · 检查更新`；有新版时同一行变成 `v1.7.0 · 发现 v1.7.1 · 更新`。
- **没有红点、角标、NEW 贴纸、弹窗、托盘图标变化、系统通知或提示音**；不会自动下载或强制更新。
- 点击这行灰色小字：检查更新；若有新版则直接下载 → 校验 GitHub Release 的 SHA-256 → 自动退出旧版、替换原 exe、重启新版；设置与开机自启路径保留。
- 只有 GitHub 更新查询/下载会联网；无遥测、不传本机数据；断网或查询失败时静默忽略，猫咪照常离线使用。
- **1.6.1 及更早版本没有更新模块**：需要手动更新到 1.7.0 一次；从 1.7.0 开始，以后再发新版即可在控制台点击灰色文字一键更新。

<img src="docs/local-studio-update.png" alt="标题栏灰色小字：v1.7.0 · 发现 v1.7.1 · 更新（无红点/角标）" width="732"/>

---

## 🆕 1.6 新增：2.2 互动陪伴

- **三种陪伴方式**：智能陪伴（保持距离、松手才拍爪、滚动翻一圈、拖选跟远）/ 贴身互动（紧跟鼠标，骑在拖选侧上方推毛线）/ 靠边休息（左上/右上/左下/右下/自由定位，可摸头）。
- **跟随距离**：近一点 / 适中 / 多留空间；支持 3 秒倒计时取点或控制台聚焦时按 `F2` 取点。
- **拖选文字推毛线（贴身互动）**：拖动时小猫会做一个腾空跳跃，跳到与拖动方向垂直的一侧（横向拖默认上方，竖向拖默认左侧；靠近屏幕边缘自动改跳远离边缘的一侧），再保持这个偏移平行推毛线球，不挡选区和手；在文本光标上按下不会先挥爪。
- **连续滚轮**：保持滚动姿态，约每两圈直接叠加一次腾空跳跃，落地立刻继续滚；没有站立前摇/后摇和停顿。
- **转晕**：智能陪伴下贴近小猫小范围连续绕 3 圈才会转晕（单圈/大圈不会）；任何模式猛甩 4 下仍会转晕。
- **减少动作**：强制安静智能跟随，关闭点击/滚轮/飞扑/抚摸/随机小动作与音效。
- **全屏时自动收起**（默认关闭）：前台全屏时小猫跑出屏幕，退出后跑回；与隐藏光标独立，全屏优先。
- **暂停快捷键**：默认 `Alt+Shift+P`，可改 `Ctrl+Alt+P` 或关闭；`Alt+P` / `Alt+中键` / 托盘猫头打开控制台保持不变。
- 详细行为、设置字段和兼容性见 [LOCAL_CHANGES.md](LOCAL_CHANGES.md) 的 1.6 节。

---

## 🎮 互动玩法速查

| 你的操作 | 小猫的真实反应 |
| --- | --- |
| **移到猫头/背上轻柔来回抚摸** | 原地停住、闭眼眯成月牙、歪头蹭手、翘起问号尾发出呼噜并飘暖色爱心 |
| **慢速 / 中速移动鼠标** | 悠闲慢走或轻快小跑，支撑脚贴地防滑，不会动不动乱跑乱跳 |
| **鼠标拉得很远** | 加速助跑进入扑击距离，按自然概率顿一下俯身蓄力 → 抛物线飞扑到光标旁 |
| **极高速直冲安静的小猫** | 触发稀有彩蛋：瞬间小弓背轻跳半步 + 飞机耳 + 炸毛竖尾 + 瞳孔放大 |
| **点击左键 / 右键 / 中键** | 左爪、右爪或双爪举到脸旁蓄力划弧拍下，落爪时播放音效与冲击线 |
| **按住左键拖动** | 压低身子抱住粉色毛线球并交替轻拍，松手放开（可在 Studio 关闭）；贴身互动下拖选文字会先腾空跳到拖动方向垂直的一侧再平行推球 |
| **滚动鼠标滚轮** | 团成一球翻滚；连续滚动时约每两圈在滚动姿态中腾空跳一下，落地立刻继续滚 |
| **贴近绕猫画圈** | 智能陪伴下贴近小范围连续 3 圈才转晕；贴身互动会一直跟着鼠标转 |
| **按键盘音量键** | 抬头张嘴喵叫并弹出 `MEOW!` 漫画气泡 |
| **左右轻晃 / 快速狂晃鼠标** | 开心转圈飘爱心 / 转晕跌倒仰肚绕晕星 |
| **按 `Alt+Shift+P`** | 暂停 / 继续陪伴（可在 互动设置 改为 `Ctrl+Alt+P` 或关闭） |
| **系统隐藏指针 / 前台全屏** | 小猫跑出屏幕，指针恢复或退出全屏后再从屏幕外跑回来 |
| **停下鼠标片刻** | 保持自然朝向站立 → 端坐（近处晃鼠标会光转头盯着看，偶尔洗脸/踩奶/轻拍/挠耳朵/扑蝴蝶）→ 趴下入睡飘 `Zzz` |
| **睡着后轻碰几像素 / 大幅移动** | 轻碰仅耳尖微动、睁条眼缝偷瞄一眼继续睡；明显移动后大伸懒腰打哈欠醒来 |

---

## 🚀 快速开始

1. 直接下载 [**`PawCursor.exe`**](https://github.com/xmgfzq/PawCursor/releases/latest/download/PawCursor.exe)，或下载完整压缩包 [**`PawCursor-win-x64.zip`**](https://github.com/xmgfzq/PawCursor/releases/latest/download/PawCursor-win-x64.zip)（支持 Windows 10 / 11 x64，依赖系统自带 .NET Framework 4.8）。
2. 解压后直接双击 **`PawCursor.exe`**，无需安装、无需管理员权限。**首次启动（没有 `settings.txt`）默认**：黄五一（小号）、**贴身互动**、**35% 音量**、描边开、拖动毛线球、截图隐身开、**开机自启开**；全部可在 **互动设置** 里改。已有 `settings.txt` 的老用户保持自己的花色/音量/模式等设置。1.6.1 起修复了「旧版运行时直接启动新版，两个进程都退出」的问题，现在可直接双击新版完成接管。1.6.1 及更早版本没有更新模块，需要手动更新到 1.7.0 一次；从 1.7.0 起可在控制台点击灰色更新文字自动更新。
3. 随时按 **`Alt + P`**（或 **`Alt + 鼠标中键`**、单击托盘猫头）呼出 **PawCursor Studio** 控制面板：
   - 点击右上角 `×` 或按 `Esc` 仅隐藏面板，小猫继续在桌面陪伴；
   - 点击左下角 **退出 PawCursor**（或双击托盘图标）完全退出程序。
4. **从旧版升级（v1.5.4 / 更早）**：PawCursor 是单文件程序，设置单独保存在 `%LOCALAPPDATA%\PawCursor\settings.txt`，**直接覆盖 exe 不会丢设置**。推荐做法：
   - 先退出旧版（托盘图标双击、或 Studio → 退出 PawCursor），把新版 `PawCursor.exe` 覆盖到旧 exe 同一路径后启动；或者
   - 直接双击新版 `PawCursor.exe`，旧版收到退出信号后自动关闭，**新版接管运行**（1.6.1 修复：1.6.0 及更早版本在新版启动时会两者都退出，需先退出旧版或再启动一次）；确认新版运行后，再删除旧 exe。
   - 启动时程序会把开机自启的注册表路径自动修正为新 exe 位置（若旧版路径还在且仍开启自启，请确认启动项已指向新版；也可在 互动设置 关闭再打开一次「开机自启」）。旧设置文件会自动迁移，新功能默认贴身互动。

> 💡 动画在无焦点、鼠标穿透的透明置顶层绘制，不影响任何点击与办公操作。独占全屏游戏可能遮挡小猫；隐藏系统光标的应用会让小猫自己跑出屏幕，光标恢复后再跑回来。

---

## 🔒 音效与隐私

默认音量为 `35%`，可随时静音。程序仅响应本机鼠标、滚轮、音量键与系统光标状态，3D 渲染与音效 100% 本地完成——**不记录轨迹、无遥测、不向第三方发送任何数据**。1.7 起，**打开控制台时**会静默向 GitHub 查询一次最新 Windows 版本（24 小时缓存）；只有查询更新和点击下载新版时才会发起 HTTPS 请求，不打开控制台就不联网，断网也可正常使用全部功能。1.6 起首次启动默认开启「开机自动启动」（与作者配置一致），会在当前用户启动项 `HKCU\Software\Microsoft\Windows\CurrentVersion\Run` 写入 `PawCursor` 值；可在 **互动设置 → 行为与隐私** 关闭，关闭时自动删除该值。开启逗猫指针时仅临时替换内存中的主箭头光标，切回默认、暂停或退出时自动瞬间恢复系统原生指针。

偏好设置仅保存在 `%LOCALAPPDATA%\PawCursor\settings.txt`；覆盖/更换 exe 不会修改它。全屏自动收起默认关闭，需要时在互动设置打开。

---

<details>
<summary><b>🛠️ 本地构建、自动化回归测试与代码架构（点击展开）</b></summary>

### 本地构建与自测

在 64 位 Windows PowerShell 中进入仓库根目录，使用系统自带的 64 位 `.NET Framework` 编译器即可零依赖构建：

```powershell
.\build.ps1 -Test
.\bin\PawCursor.exe
```

自测会在隐藏窗口渲染 **872 帧**，检查 15 种花色、16 种核心动作、三种拍击的落爪时刻、拖动毛线球、跌倒后补播喵叫、11 个音效事件，以及 5 种语言和不同 DPI 下的 Studio 界面。还会按 30、60、120 Hz 模拟日常操作，检查 4K 屏幕内的长距离追赶、途中改向、睡醒起跑、忙碌光标、扩展后的工作室动作（含全部 6 个新公开效果）、三连拍、动作切换、摸头、连续 17 次点击、翻滚后的恢复和拍击落点；同时验证隐藏指针去抖、屏幕外目标、真实 Kitten 跑出/回程和启动项命令格式。将环境变量 `PAWCURSOR_TEST_FRAMES` 指向已有空目录即可导出 PNG 序列。

### 代码结构

- **窗口、控制中心与本地化**：[Desktop.cs](src/Desktop.cs)、[StudioWindow.cs](src/StudioWindow.cs)、[Locale.cs](src/Locale.cs)、[Effects.cs](src/Effects.cs)
- **纯 C# 3D 表面与毛色渲染**：[Posture.cs](src/Posture.cs)、[Cat.cs](src/Cat.cs)、[Surface.cs](src/Surface.cs)、[Fur.cs](src/Fur.cs)、[Accents.cs](src/Accents.cs)
- **物理追踪、步态与状态机**：[Movement.cs](src/Movement.cs)、[Gestures.cs](src/Gestures.cs)、[Pursuit.cs](src/Pursuit.cs)、[Footwork.cs](src/Footwork.cs)、[Kitten.cs](src/Kitten.cs)、[Renderer.cs](src/Renderer.cs)
- **黄五一花纹数据**：[Spots.cs](src/Spots.cs)

本项目采用纯 C# 实现，遵循 [MIT 许可](LICENSE)。

</details>
