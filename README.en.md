> **Windows 1.8.0 release (v1.8.0-huangwuyi)**: Adds Huang Wuyi's wardrobe (small tie / scarf / Santa hat; tie and scarf are mutually exclusive, the hat can be worn alone or stacked), opened from a "Wardrobe" button under the stage with compact accessory cards. Also includes the wardrobe model and Studio polish, plus the idle-rest fix. **Fresh-install defaults**: Huang Wuyi (small), no accessories, Playful mode, 35% volume; all other interaction settings match the author's current configuration (capture hiding, auto-start and outline on; UI language follows the system). [⬇️ Download v1.8.0-huangwuyi](https://github.com/xmgfzq/PawCursor/releases/tag/v1.8.0-huangwuyi)

> **Windows 1.7.0 release (v1.7.0-huangwuyi)**: builds on the 1.5.4 custom edition with the 2.2 companion features (Smart / Playful / Rest modes, follow distance, side-hop yarn drag, release-to-swat, pounce and close 3-lap orbit, F2 / 3-second pinning, calm mode, full-screen auto-hide, pause hotkey). Hidden-pointer and full-screen auto-hide both use an animated run-out/run-in. "Interact" and "Sound settings" are merged into one of 4 tabs; Studio stays at **732×520** with a purpose-based settings panel (Companion / Behavior & privacy / Sound & interface). Playful text-drag makes a real airborne hop perpendicular to the drag direction (auto-picks the side away from a screen edge) and pushes the yarn ball in parallel; continuous scrolling keeps the roll pose and overlays a real hop every couple of turns. Quiet updates: opening Studio silently checks GitHub once (24h cache) and shows only a low-contrast grey line in the title bar (no red dot, badge, popup or system notification); clicking it downloads, verifies SHA-256 and restarts into the new version. All 21 action cards, outline toggle, capture hiding, auto-start and 15 coats (including Huang Wuyi and both Devons) remain. **Release defaults match the author's daily setup, with volume fixed at 35%**: fresh installs start on Huang Wuyi (small), Playful, 35% volume, outline on, capture hiding on and launch-at-startup on. See [LOCAL_CHANGES.md](LOCAL_CHANGES.md) §1.6. [⬇️ Download v1.7.0-huangwuyi](https://github.com/xmgfzq/PawCursor/releases/tag/v1.7.0-huangwuyi)

> **Huang Wuyi for macOS / Linux (based on 2.2)**: a [macOS Universal DMG](https://github.com/xmgfzq/PawCursor/releases/tag/v2.2.0-huangwuyi) and a [Linux / Ubuntu 26.04 build](https://github.com/xmgfzq/PawCursor/releases/tag/v2.2.0-huangwuyi-linux) are available; both start on Huang Wuyi (small) and use the 2.2 UI/actions. See [macOS install notes](https://github.com/xmgfzq/PawCursor/blob/feature/macos/macos/README.md) and [Linux install notes](https://github.com/xmgfzq/PawCursor/blob/feature/linux/linux/README.md).

> **Huang Wuyi** (based on [miniongk/PawCursor](https://github.com/miniongk/PawCursor) v1.5.4): This Windows edition adds an Outline toggle, three coats (Devon Black, Devon Left Mask, Huang Wuyi), warm-brown outline/seam colors, and the baked current Huang Wuyi look (large tilted black eye masks, forehead patches, paired nose spots, wide white lower cheeks, underside belly patch, right paw patch, near-paw dots, and a hidden mouth by default). It restores the hidden-pointer behavior as a natural run off-screen and back, adds launch-at-startup, and shows **all 21 actions/effects with real trigger instructions** in Studio's Actions tab; hard-to-wait hidden effects can be played with a button. See [LOCAL_CHANGES.md](LOCAL_CHANGES.md).

<div align="center">

# 🐾 PawCursor

**A Pure C# Real-Time 3D Desktop Kitten for Windows**  
Offline Single-File · Zero Dependencies · Transparent Click-Through · Auto-Hidden in Screen Captures

[简体中文](README.md) · **English**

[![Release](https://img.shields.io/badge/Release-v1.8.0%20Huang%20Wuyi-E87A2E?style=for-the-badge)](https://github.com/xmgfzq/PawCursor/releases/latest)
[![Platform](https://img.shields.io/badge/Windows-10%20%2F%2011%20x64-0078D6?style=for-the-badge&logo=windows)](https://github.com/xmgfzq/PawCursor/releases/latest)
[![Runtime](https://img.shields.io/badge/Pure%20C%23-Zero%20Deps-512BD4?style=for-the-badge)](src/)
[![Languages](https://img.shields.io/badge/i18n-5%20Languages-2EA043?style=for-the-badge)](src/Locale.cs)
[![License](https://img.shields.io/badge/License-MIT-6E7681?style=for-the-badge)](LICENSE)

<br/>

**[⬇️ Download PawCursor.exe directly (Huang Wuyi, v1.8.0)](https://github.com/xmgfzq/PawCursor/releases/latest/download/PawCursor.exe)** &nbsp;·&nbsp; [📦 Download ZIP](https://github.com/xmgfzq/PawCursor/releases/latest/download/PawCursor-win-x64.zip) &nbsp;·&nbsp; [📦 Releases](https://github.com/xmgfzq/PawCursor/releases) &nbsp;·&nbsp; [🐞 Issues & Ideas](https://github.com/xmgfzq/PawCursor/issues)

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
- 4 tabs: **Coats** (15 coats + size) / **Cursor** (Laser Dot, Dried Fish, Yarn Ball, Feather, Toy Mouse & Custom Import) / **Actions** (21 action cards with real triggers) / **Interact** (companion mode, follow distance, fixed position, behavior & privacy, volume, language)
- Studio stays at **732×520**; the 1.6 Interact tab is one compact panel grouped by purpose: Companion / Behavior & privacy / Sound & interface
- Automatic **Windows Light & Dark theme** adaptation and crisp **100%–200% multi-monitor HiDPI** rendering

<div align="center">
  <img src="docs/studio.png" alt="PawCursor Studio Light (Chinese) and Dark (English) mode showcase" width="900"/>
  <img src="docs/local-studio-actions.png" alt="All 21 actions/effects with their real trigger hints" width="900"/>
  <img src="docs/local-studio-settings.png" alt="1.6 Interact settings: Companion / Behavior & privacy / Sound & interface" width="900"/>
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

## 🔄 New in 1.7: Quiet Updates (No Red Dots)

- Only when **Studio is opened**, it silently asks GitHub once for the latest Windows release (24-hour cache). No background checks, no startup checks while Studio stays closed.
- The title bar shows one low-contrast grey line: `v1.7.0 · Check updates`; when a newer version exists it becomes `v1.7.0 · v1.7.1 available · Update` in the same muted style.
- **No red dot, badge, NEW sticker, popup, tray icon change, system notification or sound**; nothing downloads or installs automatically.
- Clicking that grey line checks for updates; if a newer release exists it downloads `PawCursor.exe`, verifies the GitHub Release SHA-256, exits the old version, replaces the exe and restarts. Settings and the auto-start path stay intact.
- Only update checks/downloads touch the network (GitHub HTTPS). No telemetry; offline use is unaffected and failures are ignored silently.
- **1.6.1 and earlier have no updater**: update to 1.7.0 manually once; from 1.7.0 onward, future versions can be installed with a single click on that grey text.

<img src="docs/local-studio-update.png" alt="Muted title-bar text: v1.7.0 · v1.7.1 available · Update (no red dot or badge)" width="732"/>

---

## 🆕 New in 1.6: 2.2 Companion Features

- **Three companion modes**: Smart (keeps distance, swats on release, one roll per scroll burst, follows wider on text drag) / Playful (follows closely, hops aside while pushing the yarn ball) / Rest (fixed corners or custom pin; petting still works).
- **Follow distance**: Close / Medium / Extra space; pin with a 3-second countdown or `F2` while Studio is focused.
- **Playful text-drag with yarn**: the cat makes a real airborne hop perpendicular to the drag direction (above for a horizontal drag, left for a vertical one; near a screen edge it automatically picks the side away from that edge), then pushes the yarn ball in parallel so the selection stays visible. No press-time swat over a text cursor.
- **Continuous scrolling**: keeps the rolling pose and overlays a real airborne hop about every two turns, landing straight back into the roll with no standing wind-up/recovery or dead pause.
- **Dizzy orbit (Smart)**: three close laps around a mostly stationary cat trigger the dizzy fall; one lap or wide circles do not. A hard 4-shake still triggers dizziness in any mode.
- **Calm mode**: quiet Smart following; ignores clicks, scroll, pounces, petting, idle quirks and audio.
- **Full-screen auto-hide** (off by default): the cat runs off-screen when a foreground app covers the monitor, and runs back in on exit; independent of hidden-pointer logic, full-screen wins when both apply.
- **Pause hotkey**: default `Alt+Shift+P`, configurable to `Ctrl+Alt+P` or off. `Alt+P` / `Alt+Middle-Click` / tray icon still open Studio.
- Full behavior, settings fields and compatibility notes: [LOCAL_CHANGES.md](LOCAL_CHANGES.md) §1.6.

---

## 🎮 Interactive Guide

| Your Input | Kitten Reaction |
| --- | --- |
| **Gently stroke kitten's head / back** | Stops, closes eyes into happy crescents, leans cheek into your cursor, raises a question-mark tail, purrs & floats hearts |
| **Move mouse slowly / briskly** | Smoothly blends between calm walking, light trotting & full galloping with anti-slip footwork |
| **Move mouse very far away** | Sprints into striking range, then probabilistically pauses in a hunter crouch and leaps parabolically onto your cursor |
| **Dart cursor rapidly right onto resting cat** | Rare Easter egg: startled arched-back mini-hop, airplane ears, puffed tail & dilated hunter pupils |
| **Left / Right / Middle click** | Winds up left, right, or both paws and arc-swats onto cursor with sound & comic impact rays |
| **Left-click & drag** | Crouches and playfully bats a rolling pink yarn ball (toggleable in Studio); in Playful mode, dragging over text first hops perpendicular to the drag and pushes the ball from that side |
| **Scroll mouse wheel** | Tucks into a ball and somersault-rolls; continuous scrolling adds a real airborne hop about every two turns and continues rolling immediately |
| **Circle close around the cat** | Smart: three close laps make it dizzy; Playful keeps following the pointer instead of freezing |
| **Press volume keys** | Looks up, meows aloud & pops a `MEOW!` speech bubble |
| **Gentle / Rapid mouse shake** | Happy 360° spin with hearts / Dizzy tumble onto belly with orbiting stars |
| **Press `Alt+Shift+P`** | Pause / resume the companion (configurable in Interact settings) |
| **System pointer hides / full-screen app** | The cat runs off-screen and runs back in after the pointer returns or full screen ends |
| **Pause mouse** | Keeps natural arrival angle → sits (watches nearby cursor moves; occasionally washes, kneads, pokes, scratches ear or bats invisible butterflies) → curls up & sleeps (`Zzz`) |
| **Tiny nudge vs. clear move while asleep** | Tiny nudge triggers a lazy ear-twitch & eye-slit peek; moving away wakes it with a big stretch & yawn |

---

## 🚀 Getting Started

1. Download [**`PawCursor.exe`**](https://github.com/xmgfzq/PawCursor/releases/latest/download/PawCursor.exe) directly, or grab the full [**`PawCursor-win-x64.zip`**](https://github.com/xmgfzq/PawCursor/releases/latest/download/PawCursor-win-x64.zip) (Windows 10 / 11 x64, uses built-in .NET Framework 4.8).
2. Extract and double-click **`PawCursor.exe`** — no installer, no admin privileges required. **Fresh-install defaults (no `settings.txt`)**: Huang Wuyi (small), **Playful**, **35% volume**, outline on, yarn on, capture hiding on, **launch at startup on**; everything is editable under **Interact**. Existing `settings.txt` users keep their coats/volume/mode. 1.6.1 fixed the takeover bug where launching the new exe while an old instance was running closed both processes; now double-clicking the new exe directly takes over. Versions up to 1.6.1 have no updater, so update to 1.7.0 manually once; from 1.7.0 onward future versions can be installed with one click on the quiet title-bar text.
3. Press **`Alt + P`** (or **`Alt + Middle-Click`**, or click the tray icon) anytime to open **PawCursor Studio**:
   - Closing the panel (`×` or `Esc`) hides the window while your kitten stays active on the desktop.
   - Click **Quit PawCursor** (or double-click the tray icon) to exit completely.
4. **Upgrading from an older version (v1.5.4 or earlier)**: PawCursor is a single exe and preferences live separately in `%LOCALAPPDATA%\PawCursor\settings.txt`, so **replacing the exe keeps your settings**. Recommended:
   - Quit the old version (tray double-click or Studio → Quit PawCursor), replace the old exe with the new one at the same path, then launch; or
   - Launch the new `PawCursor.exe` directly — the old instance receives an exit signal and closes, and the **new process takes over** (fixed in 1.6.1; in 1.6.0 and earlier, launching the new exe while the old one ran closed both, so quit first or launch again); once the new one is running, delete the old exe.
   - On startup the auto-start registry value is reconciled to the running exe path (if auto-start is on). Old settings migrate automatically; the 2.2 features default to Playful.

---

## 🔒 Audio & Privacy

Default volume is `35%` and can be muted anytime. PawCursor listens solely to local pointer movement, scroll wheel, volume keys, and cursor busy state. Rendering and audio are 100% local — **no telemetry and no data sent to third parties**. Starting with 1.7, **opening Studio** performs one silent GitHub check for the latest Windows release (24-hour cache); only that check and a user-clicked download make HTTPS requests to GitHub. If Studio is never opened, nothing networks; all features work offline. Starting with 1.6, **launch at startup is on by default** on a fresh install (matching the author's setup) and writes the `PawCursor` value under `HKCU\Software\Microsoft\Windows\CurrentVersion\Run`; turn it off in **Interact → Behavior & privacy** and the value is removed. Toy cursors replace only the in-memory main arrow while active and automatically restore your Windows default cursor on pause or exit.

Preferences are saved in `%LOCALAPPDATA%\PawCursor\settings.txt`; replacing the exe does not touch them. Full-screen auto-hide is off by default and can be enabled in Interact settings.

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
