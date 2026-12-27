> **Huang Wuyi for macOS / Linux (based on 2.2)**: a [macOS Universal DMG](https://github.com/xmgfzq/PawCursor/releases/tag/v2.2.0-huangwuyi) and a [Linux / Ubuntu 26.04 build](https://github.com/xmgfzq/PawCursor/releases/tag/v2.2.0-huangwuyi-linux) are available; both start on Huang Wuyi (small) and use the 2.2 UI/actions. See [macOS install notes](https://github.com/xmgfzq/PawCursor/blob/feature/macos/macos/README.md) and [Linux install notes](https://github.com/xmgfzq/PawCursor/blob/feature/linux/linux/README.md).

> **Huang Wuyi** (based on [miniongk/PawCursor](https://github.com/miniongk/PawCursor) v1.5.4): This version adds an Outline toggle, three coats (Devon Black, Devon Left Mask, Huang Wuyi), warm-brown outline/seam colors, and the baked current Huang Wuyi look (large tilted black eye masks, forehead patches, paired nose spots, wide white lower cheeks, underside belly patch, right paw patch, near-paw dots, and a hidden mouth by default). It restores the hidden-pointer behavior as a natural run off-screen and back, adds a launch-at-Windows-startup toggle, and shows **all 21 actions/effects with real trigger instructions** in Studio's Actions tab; hard-to-wait hidden effects can be played with a button. See [LOCAL_CHANGES.md](LOCAL_CHANGES.md).

<div align="center">

# 🐾 PawCursor

**A Pure C# Real-Time 3D Desktop Kitten for Windows**  
Offline Single-File · Zero Dependencies · Transparent Click-Through · Auto-Hidden in Screen Captures

[简体中文](README.md) · **English**

[![Release](https://img.shields.io/badge/Release-v1.5.4%20Huang%20Wuyi-E87A2E?style=for-the-badge)](https://github.com/xmgfzq/PawCursor/releases/latest)
[![Platform](https://img.shields.io/badge/Windows-10%20%2F%2011%20x64-0078D6?style=for-the-badge&logo=windows)](https://github.com/xmgfzq/PawCursor/releases/latest)
[![Runtime](https://img.shields.io/badge/Pure%20C%23-Zero%20Deps-512BD4?style=for-the-badge)](src/)
[![Languages](https://img.shields.io/badge/i18n-5%20Languages-2EA043?style=for-the-badge)](src/Locale.cs)
[![License](https://img.shields.io/badge/License-MIT-6E7681?style=for-the-badge)](LICENSE)

<br/>

**[⬇️ Download PawCursor.exe directly (Huang Wuyi, v1.5.4)](https://github.com/xmgfzq/PawCursor/releases/latest/download/PawCursor.exe)** &nbsp;·&nbsp; [📦 Download ZIP](https://github.com/xmgfzq/PawCursor/releases/latest/download/PawCursor-win-x64.zip) &nbsp;·&nbsp; [📦 Releases](https://github.com/xmgfzq/PawCursor/releases) &nbsp;·&nbsp; [🐞 Issues & Ideas](https://github.com/xmgfzq/PawCursor/issues)

<br/>

<img src="docs/actions.gif" alt="A Siamese kitten runs, pounces, bats at the pointer with both paws, leans into a head scratch and gives chase again" width="1200"/>

<sub>Choreographed with PawCursor’s animation engine. The camera follows the chase and holds still while the kitten sits. Your desktop stays still.</sub>

</div>

## Inspiration and thanks

Bitan’s **Cat Cursor** inspired PawCursor. Watching that little cat chase the pointer and settle down for a nap made us want a companion like that on our own Windows desktops.

Since then, PawCursor has grown its own animation system, 15 coats (including the Devon and Huang Wuyi additions in this version), interactive cursor toys and the Studio control panel. The two products now differ considerably in features and how you interact with them. We’re grateful to Bitan for the idea that got us started.

If you enjoy the idea, please [support Bitan by buying the original Cat Cursor on its official website](https://www.catcursor.space/).

## Play with your kitten

Move the pointer away to coax your kitten into a run and a pounce. Once it sits down, gently stroke its head. Click the left or right button (or press both almost together) for a left, right or two-paw swat. Leave the pointer still and you might catch the kitten washing its face, kneading or batting at an imaginary butterfly. **Every action/effect and its real trigger is listed in Studio → Actions; hard-to-wait effects (pet purr, startle hop, ear scratch, butterfly catch, hold yarn, busy spinner) can also be played with a button.**

**v1.5.4** gives the kitten a steadier crouch before a pounce, clearer swats and planted steps through turns. It stretches as it wakes from a nap. Try the triple swat in Studio to see the left paw, right paw and both paws land in sequence.

---

## 🐱 15 Seamless 3D Plush Coats

Real-time articulated 3D projection with **C1 polynomial smooth-max limb fusion** eliminates shoulder and hip creases while flowing every stripe, saddle, shaded tipping, and bicolor patch continuously across the body:

<div align="center">
  <img src="docs/coats.png" alt="12 coats: Black Cat, Orange Tabby, White Heart, Calico, Silver Tabby, Mackerel Tabby, Siamese, Tuxedo Cat, Ragdoll, British Blue, Golden Shaded, and Silver Shaded" width="900"/>
  <p><sub>The image shows the original 12 coats. The Devon Black, Devon Left Mask and Huang Wuyi additions in this version are described in <a href="LOCAL_CHANGES.md">LOCAL_CHANGES.md</a>.</sub></p>
</div>

---

## 🎛️ PawCursor Studio Control Panel

No more clunky taskbar right-click menus! Press **`Alt + P`** anytime (or `Alt + Middle-Click`, or click the tray icon) to open the frameless rounded Studio window:

- **Live 60fps 3D Interactive Stage** on the left — preview coats, toy cursors, gestures, and live eye-tracking
- Clean tabbed layout for **15 Coats (+ Surprise Me) & Size / Toy Cursor Pointers (Laser Dot, Dried Fish, Yarn Ball, Feather, Toy Mouse & Custom Import) / 21 Action Cards with real triggers / Volume, Yarn, Capture Hide, Launch at Startup & 5 Languages**
- Automatic **Windows Light & Dark theme** adaptation and crisp **100%–200% multi-monitor HiDPI** rendering

<div align="center">
  <img src="docs/studio.png" alt="PawCursor Studio Light (Chinese) and Dark (English) mode showcase" width="900"/>
  <img src="docs/local-studio-actions.png" alt="All 21 actions/effects with their real trigger hints" width="900"/>
</div>

---

## ✨ Highlights

| Area | What Makes It Special |
| --- | --- |
| 🎨 **Pure C# 3D Engine** | Single-file offline executable with zero WebView2/runtime installs; smooth-max plush limb fusion, sub-millisecond direct renderer (`0.88 ms/frame`) & true 3D Z-buffered yarn ball |
| 🎯 **Toy Cursor Pointers** | Turn your Windows main cursor into a **Laser Dot (with optional dynamic glow trail), Dried Fish, Yarn Ball, Feather Toy, Toy Mouse**, or custom `.cur/.ico/.png` — with live feline toy reactions and automatic restore on exit/pause |
| 👀 **True Feline Expressions** | **Dynamic hunter pupil dilation** (relaxed vertical almond vs. excited boba orbs), irregular natural blinking & affectionate slow-blinks, independent ear flicks & spring ear physics |
| 🏃 **Liquid-Cat Dynamics** | Unified Walk → Trot → Gallop blendspace, **head-first wave turning** (head → shoulders → hips → rudder tail), high-speed brake dip & organic rest-distance variation |
| 🙈 **Invisible in Screen Capture** | Powered by native Windows `WDA_EXCLUDEFROMCAPTURE` — stays visible on your monitor while automatically hiding from screenshots, recordings & screen shares (toggleable anytime) |
| 🌐 **5 Built-in Languages** | **简体中文, 繁體中文, English, 日本語, 한국어** — auto-detects Windows locale on first launch and switches live without restarting |

---

## 🎮 Interactive Guide

| Your Input | Kitten Reaction |
| --- | --- |
| **Gently stroke kitten's head / back** | Stops, closes eyes into happy crescents, leans cheek into your cursor, raises a question-mark tail, purrs & floats hearts |
| **Move mouse slowly / briskly** | Smoothly blends between calm walking, light trotting & full galloping with anti-slip footwork |
| **Move mouse very far away** | Sprints into striking range, then probabilistically pauses in a hunter crouch and leaps parabolically onto your cursor |
| **Dart cursor rapidly right onto resting cat** | Rare Easter egg: startled arched-back mini-hop, airplane ears, puffed tail & dilated hunter pupils |
| **Left / Right / Middle click** | Winds up left, right, or both paws and arc-swats onto cursor with sound & comic impact rays |
| **Left-click & drag** | Crouches and playfully bats a rolling pink yarn ball (toggleable in Studio) |
| **Scroll mouse wheel** | Tucks into a ball and somersault-rolls |
| **Press volume keys** | Looks up, meows aloud & pops a `MEOW!` speech bubble |
| **Gentle / Rapid mouse shake** | Happy 360° spin with hearts / Dizzy tumble onto belly with orbiting stars |
| **Pause mouse** | Keeps natural arrival angle → sits (watches nearby cursor moves; occasionally washes, kneads, pokes, scratches ear or bats invisible butterflies) → curls up & sleeps (`Zzz`) |
| **Tiny nudge vs. clear move while asleep** | Tiny nudge triggers a lazy ear-twitch & eye-slit peek; moving away wakes it with a big stretch & yawn |

---

## 🚀 Getting Started

1. Download [**`PawCursor.exe`**](https://github.com/xmgfzq/PawCursor/releases/latest/download/PawCursor.exe) directly, or grab the full [**`PawCursor-win-x64.zip`**](https://github.com/xmgfzq/PawCursor/releases/latest/download/PawCursor-win-x64.zip) (Windows 10 / 11 x64, uses built-in .NET Framework 4.8).
2. Extract and double-click **`PawCursor.exe`** — no installer, no admin privileges required. **Fresh installs start on Huang Wuyi (small size)**, so the same look appears immediately with no configuration; switch coats or size in Studio → Coats.
3. Press **`Alt + P`** (or **`Alt + Middle-Click`**, or click the tray icon) anytime to open **PawCursor Studio**:
   - Closing the panel (`×` or `Esc`) hides the window while your kitten stays active on the desktop.
   - Click **Quit PawCursor** (or double-click the tray icon) to exit completely.

---

## 🔒 Audio & Privacy

Default volume is `35%` and can be muted anytime. PawCursor listens solely to local pointer movement, scroll wheel, volume keys, and cursor busy state. Everything is rendered and played 100% locally — **zero telemetry and zero network requests**. By default it makes no Registry edits and adds no startup entries; only when you turn on **Launch at Windows startup** does it write the `PawCursor` value under `HKCU\Software\Microsoft\Windows\CurrentVersion\Run` for the current user (and remove it when turned off). Toy cursors replace only the in-memory main arrow while active and automatically restore your Windows default cursor on pause or exit.

Preferences are saved in `%LOCALAPPDATA%\PawCursor\settings.txt`.

---

<details>
<summary><b>🛠️ Building Locally, Deterministic Testing & Architecture (Click to expand)</b></summary>

### Build & Test

Run from 64-bit Windows PowerShell in the repository root using the built-in 64-bit `.NET Framework` compiler:

```powershell
.\build.ps1 -Test
.\bin\PawCursor.exe
```

The automated test renders **872 deterministic frames** in a hidden window and silently verifies all 15 coats, 16 core actions, timed left/right/both paw impacts, yarn dragging, queued meow during fall, 11 audio cues, and all 5 UI locales across `100%–200%` physical DPI snapshots. Additional tests simulate ordinary input at 30, 60 and 120 Hz, including long chases on a 4K display, direction changes, waking up, busy pointers, the expanded Studio action set (including all six newly exposed effects), triple swats, gesture transitions, petting, 17 rapid clicks, recovery from a roll and paw placement; they also verify hidden-pointer debounce, the off-screen lure, a real kitten running out and returning, and the startup-entry command format. Set `PAWCURSOR_TEST_FRAMES` to an existing empty directory to export every frame as PNG.

### Project Layout

- **Window, Studio UI & Localization**: [Desktop.cs](src/Desktop.cs), [StudioWindow.cs](src/StudioWindow.cs), [Locale.cs](src/Locale.cs), [Effects.cs](src/Effects.cs)
- **Pure C# 3D Surface & Fur Renderer**: [Posture.cs](src/Posture.cs), [Cat.cs](src/Cat.cs), [Surface.cs](src/Surface.cs), [Fur.cs](src/Fur.cs), [Accents.cs](src/Accents.cs)
- **Chasing Physics, Gait Blendspace & State Machine**: [Movement.cs](src/Movement.cs), [Gestures.cs](src/Gestures.cs), [Pursuit.cs](src/Pursuit.cs), [Footwork.cs](src/Footwork.cs), [Kitten.cs](src/Kitten.cs), [Renderer.cs](src/Renderer.cs)
- **Huang Wuyi markings data**: [Spots.cs](src/Spots.cs)

Pure C# implementation released under the [MIT License](LICENSE).

</details>
