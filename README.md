<div align="center">

<img src="banner.svg" alt="KeySwitch — Right Alt + Shift toggles Arabic and English, both ways" width="100%">

**Make `Right Alt + Shift` toggle Arabic ⇄ English — both ways — on Windows 10/11.**

[![Platform](https://img.shields.io/badge/Platform-Windows%2010%20%7C%2011%20(x64)-0078D6?logo=windows&logoColor=white)](#-requirements)
[![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.x-512BD4?logo=dotnet&logoColor=white)](#-requirements)
[![Size](https://img.shields.io/badge/size-8%20KB-success)](#)
[![No admin](https://img.shields.io/badge/admin-not%20required-34d399)](#-installation)
[![License](https://img.shields.io/badge/license-MIT-22c55e)](LICENSE)

[Features](#-features) · [Requirements](#-requirements) · [Install](#-installation) · [Usage](#-usage) · [How it works](#-how-it-works) · [Troubleshooting](#-troubleshooting) · [العربية](#-بالعربي)

</div>

---

## The problem

On many Windows setups `Left Alt + Shift` switches the input language both ways, but `Right Alt + Shift` (Right Alt is **AltGr** — Ctrl + Alt under the hood) either switches **one way only** (typically English → Arabic) or does nothing at all, because the active keyboard layout swallows the `AltGr + Shift` combination.

## The fix

**KeySwitch** is a tiny (~8 KB) tray-less background tool written in C#. It captures `Right Alt + Shift` with a low-level keyboard hook and replays a clean `Left Alt + Shift`, so Windows performs its own **native** language toggle — Arabic ⇄ English, both directions, with the usual language toast.

No drivers. No registry changes. No admin rights. No UI.

---

## ✨ Features

| | |
|---|---|
| 🔁 **Two-way toggle** | `Right Alt + Shift` flips Arabic ⇄ English in both directions |
| ⌨️ **Works with left or right Shift** | `Right Alt + Left Shift` and `Right Alt + Right Shift` both trigger the switch |
| 🪶 **Featherweight** | A single ~8 KB `.exe`, event-driven (~0% CPU when idle) |
| 🔒 **No admin required** | Installs per-user into `%LOCALAPPDATA%\KeySwitch` |
| 🚀 **Auto-start** | Adds a shortcut to the user's Startup folder — runs on every sign-in |
| 🧩 **Non-invasive** | `Left Alt + Shift`, `Win + Space` and the language bar keep working natively |
| 🛡️ **Single instance** | A built-in `Mutex` prevents duplicate copies |
| 📜 **Open source** | One readable C# file, built with the C# compiler that ships with Windows |

---

## 📋 Requirements

| Requirement | Details |
|---|---|
| **OS** | Windows 10 or Windows 11 (64-bit) · tested on Windows 11 26H2 (Build 26300) |
| **Runtime** | .NET Framework 4.x — included with Windows 10/11, nothing to install |
| **Languages** | **Arabic** and **English** keyboard layouts added in Windows Settings (see below) |
| **Privileges** | None — no administrator rights needed |
| **Hardware** | Any keyboard with a Right Alt key |

### Add Arabic & English (one-time check)

If the Arabic keyboard isn't added yet, or the language bar doesn't show both languages:

1. Open **Settings** → **Time & language** → **Language & region**.
2. Under **Preferred languages**, make sure both **English** and **العربية (مصر)** are listed.
   * Not there? Click **Add a language** → search **العربية** → **Next** → keep *Set as my Windows display language* unchecked → **Install**.
3. Both keyboards are enabled by default after install. You can verify under the language of your choice → **Options** → **Keyboards**.
4. Press `Win + Space` once to confirm you can see and switch between **English (United States)** and **العربية (مصر)**.

> KeySwitch works with **any two or more layouts** — Arabic/English is just the most common pair.

---

## 🚀 Installation

<img src="install.svg" alt="Install KeySwitch in 3 steps: download and extract, run install.bat, press Right Alt + Shift" width="100%">

### Option A — One click (recommended)

1. Click **Code → Download ZIP** on this repository (or `git clone` it) and extract the folder anywhere.
2. Double-click **`install.bat`**.
3. Done. The script will:
   * copy `KeySwitch.exe` to `%LOCALAPPDATA%\KeySwitch\`
   * add a shortcut to your Startup folder (`shell:startup`)
   * start KeySwitch immediately — and it starts automatically with every sign-in.

### Option B — PowerShell (scriptable)

```powershell
git clone https://github.com/Mohamed1Elkholy/KeySwitch.git
cd KeySwitch
powershell -NoProfile -ExecutionPolicy Bypass -File .\install.ps1
```

### Option C — Manual installation

No scripts, just three small steps:

1. Create the folder `%LOCALAPPDATA%\KeySwitch` and copy `KeySwitch.exe` into it.
2. Press `Win + R`, type `shell:startup` and press **Enter**.
3. Create a shortcut to `%LOCALAPPDATA%\KeySwitch\KeySwitch.exe` inside the Startup folder, then double-click `KeySwitch.exe` once.

### Option D — Build from source

The only tool you need is the C# compiler bundled with Windows (.NET Framework 4.x):

```powershell
# from the repository root
powershell -NoProfile -ExecutionPolicy Bypass -File .\build.ps1
```

or directly:

```bat
C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe /target:winexe /optimize /out:KeySwitch.exe KeySwitch.cs
```

> **SmartScreen note:** `KeySwitch.exe` is an unsigned community build. If Windows shows *"Windows protected your PC"*, click **More info → Run anyway**. The full source lives in [`KeySwitch.cs`](KeySwitch.cs) — about 250 lines, nothing hidden.

---

## 🎹 Usage

Press **`Right Alt + Shift`** (with either the left or right Shift key) to toggle between **العربية** and **English** — in both directions.

| Shortcut | Action |
|---|---|
| `Left Alt + Shift` | Native Windows language toggle (unchanged) |
| `Right Alt + Shift` | Toggles Arabic ⇄ English in both directions ⚡ |
| `Win + Space` | Windows language switcher (unchanged) |

**What runs after install**

| Item | Location |
|---|---|
| Program | `%LOCALAPPDATA%\KeySwitch\KeySwitch.exe` |
| Auto-start shortcut | `%APPDATA%\Microsoft\Windows\Start Menu\Programs\Startup\KeySwitch.lnk` |
| Log (for troubleshooting) | `%LOCALAPPDATA%\KeySwitch\keyswitch.log` |

Start it manually any time with **`start.bat`** (or by double-clicking `KeySwitch.exe`). Only one instance runs at a time.

---

## 🧠 How it works

<img src="how-it-works.svg" alt="How KeySwitch works: Right Alt + Shift is captured by a low-level keyboard hook, a clean Left Alt + Shift is synthesized, and Windows toggles Arabic and English natively" width="100%">

1. A **`WH_KEYBOARD_LL`** low-level keyboard hook watches for the `Right Alt + Shift` chord.
2. When Right Alt is held and Shift (left or right) is pressed, the chord is **swallowed** so neither Windows nor the layout sees it.
3. KeySwitch releases the AltGr state (`RAlt up`, `LCtrl up`) and synthesizes a clean **`Left Alt + Shift`**.
4. Windows performs its normal language switch — both directions, with the language toast.
5. Every event KeySwitch injects is tagged with `dwExtraInfo = 0x4B535701`, so the hook always lets its own events through without looping.

---

## 📁 Repository structure

```text
KeySwitch/
├── KeySwitch.exe          # Ready-to-run binary (no console window)
├── KeySwitch.cs           # Full source code (C# / .NET Framework 4.x)
├── start.bat              # Quick launcher
├── install.bat / .ps1     # Per-user install + Startup shortcut + start now
├── uninstall.bat / .ps1   # Remove shortcut, files and stop the process
├── build.ps1              # Rebuild KeySwitch.exe from source
├── README.md              # You are here
├── LICENSE                # MIT
├── banner.svg             # README illustration (banner)
├── install.svg            # README illustration (install steps)
└── how-it-works.svg      # README illustration (how it works)
```

---

## 🩺 Troubleshooting

| Symptom | Fix / Explanation |
|---|---|
| Nothing happens in one specific app | If that app runs **as Administrator**, Windows (UIPI) blocks a non-elevated tool from injecting keys into it. Use `Left Alt + Shift` or `Win + Space` inside elevated windows. |
| Shortcut does nothing anywhere | Make sure `KeySwitch.exe` is running: open **Task Manager** and look for `KeySwitch.exe`, or run `start.bat`. |
| Need to check activity | Open `%LOCALAPPDATA%\KeySwitch\keyswitch.log` — each toggle is logged (`Toggle #N triggered`). |
| SmartScreen warning on first run | Unsigned exe: click **More info → Run anyway** (or build it yourself with `build.ps1`). |
| Conflicts with another remapper | If you use PowerToys Keyboard Manager, AutoHotkey, SharpKeys, etc. with a rule on `AltGr + Shift`, remove or adjust that rule. |
| Nothing to switch between | Add both languages in **Settings → Time & language → Language & region** (see [Requirements](#-requirements)). |

---

## 🗑️ Uninstall

Double-click **`uninstall.bat`**, or run:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\uninstall.ps1
```

Or manually: end `KeySwitch.exe` in Task Manager → delete the `KeySwitch.lnk` shortcut from `shell:startup` → delete `%LOCALAPPDATA%\KeySwitch`.

---

## 📄 License

Released under the [MIT License](LICENSE).

---

## 🇪🇬 بالعربي

**KeySwitch** أداة صغيرة (~8 KB) لـ Windows 10/11 بتخلي **`Right Alt + Shift`** يبدّل لغة الإدخال بين **العربي والإنجليزي في الاتجاهين** (زي `Left Alt + Shift` بالظبط) — من غير صلاحيات أدمن، ومن غير أي تعديل في الريجستري.

### المتطلبات
- Windows 10 أو 11 (64-bit).
- لا تحتاج تثبيت أي شيء إضافي — .NET Framework 4.x موجود أصلاً في الويندوز.
- يكون عندك **لغتين مضافتين** في الإعدادات: Settings → Time & language → Language & region (English + العربية).

### التثبيت
1. من الريبو اضغط **Code → Download ZIP** وفك الضغط في أي مكان.
2. دبل كليك على **`install.bat`**.
3. خلاص ✅ — البرنامج بيتنسخ لـ `%LOCALAPPDATA%\KeySwitch`، ويتضاف لبدء التشغيل التلقائي، ويشتغل على طول.

### الاستخدام
اضغط **`Right Alt + Shift`** — اللغة تبدّل عربي ⇄ إنجليزي في الاتجاهين. (`Left Alt + Shift` و `Win + Space` شغالين عادي زي ما هما.)

### إلغاء التثبيت
دبل كليك على **`uninstall.bat`**.

### ملاحظة
لو النافذة النشطة شغالة **كـ Administrator** (مثلاً Terminal كأدمن)، الـ `Right Alt + Shift` ممكن ما يشتغلش جواها بسبب سياسة UIPI في ويندوز — استخدم `Left Alt + Shift` جواها.

<div align="center">

**Made with ❤️ for bilingual Windows users — Arabic ⇄ English, both ways.**

</div>
