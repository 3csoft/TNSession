# TNSession — Session Indicator for Quantower

A Quantower **indicator** that highlights **Asia**, **London**, and **New York** intraday sessions on the price chart. For each session it draws a semi-transparent box between the session high and low, optional **midline**, and optional **extensions** of high, low, and midline beyond the session end (for a configurable number of hours).

The indicator appears in Quantower under the name **Session Indicator - Fixed Extension**.

## Requirements

- **Quantower** with scripting support (indicator host).
- **.NET 8 SDK** — only if you build from source (project targets `net8.0`).

## Install

Quantower loads custom indicators from the user **settings** tree (not from `Program Files`). The usual folder on Windows is:

`C:\Quantower\Settings\Scripts\Indicators\TNSession\`

Create the `TNSession` subfolder if it does not exist. After copying, restart Quantower (or reload scripts if your build supports it), then add the indicator from the chart: **Indicators → Custom → Session Indicator - Fixed Extension**.

If your Quantower profile lives elsewhere (for example `C:\AMP Quantower\...`), use your actual `...\Settings\Scripts\Indicators\TNSession\` path below.

### Option A: pre-built files from `dist/` (no compilation)

This repository ships a **Release** build under [`dist/`](dist/). It contains `TNSession.dll` plus companion files the compiler emits (for example `TNSession.deps.json`). Copy **everything** from `dist/` **except** `README.txt` into the Quantower indicators folder above.

PowerShell (from your cloned repo root):

```powershell
$dest = "C:\Quantower\Settings\Scripts\Indicators\TNSession"
New-Item -ItemType Directory -Force -Path $dest | Out-Null
Copy-Item -Path ".\dist\*.dll",".\dist\*.deps.json" -Destination $dest -Force -ErrorAction SilentlyContinue
```

### Option B: build from source

Requires `TradingPlatform.BusinessLayer.dll` from your Quantower install (compile-time reference only).

```powershell
git clone https://github.com/3csoft/TNSession.git
cd TNSession
dotnet build TNSession/TNSession.csproj -c Release
```

The build writes the indicator into your Quantower indicators folder **and** refreshes the repo-root `dist/` folder on **Release** builds so maintainers can commit updated binaries.

Optional environment variables (if unset, the `.csproj` defaults apply):

| Variable | Default (example) | Purpose |
| --- | --- | --- |
| `QuantowerBin` | `C:\AMP Quantower\TradingPlatform\v1.144.4\bin` | Folder with `TradingPlatform.BusinessLayer.dll` |
| `QuantowerIndicators` | `C:\AMP Quantower\Settings\Scripts\Indicators\TNSession` | Where the built `.dll` is copied |

```powershell
setx QuantowerBin "C:\Quantower\TradingPlatform\v1.146.0\bin"
setx QuantowerIndicators "C:\Quantower\Settings\Scripts\Indicators\TNSession"
```

Open a fresh shell after `setx` for the values to be visible.

#### Maintainer: refresh `dist/` before pushing

```powershell
dotnet build TNSession/TNSession.csproj -c Release
git add dist/
git status
```

## Usage

1. Open a **chart** (the indicator draws on the main price pane; `SeparateWindow` is `false`).
2. Add **Session Indicator - Fixed Extension** from the indicators list.
3. Adjust **input parameters** as needed.

Session windows use **time-of-day** (hour and minute) on the chart’s time axis. Align start/end hours with the **timezone** your chart uses (e.g. exchange or platform setting).

### General parameters

| Parameter | Description |
|-----------|-------------|
| **Extension (hours)** | How far past the session end the extension lines run (1–168). |
| **Line width** | Pen width for borders and lines (1–10). |
| **Extension color** | Color for extended segments (high, low, mid). |
| **Extension dash style** | Dash style for extensions. |
| **Middle line dash style** | Dash style for the midline inside the session box. |

### Per session (Asia / London / NY)

For each of the three sessions you can set:

| Parameter | Description |
|-----------|-------------|
| **Start hour / minute** | Session start (0–23 / 0–59). |
| **End hour / minute** | Session end (same ranges). Sessions crossing midnight are supported (start after end). |
| **Rectangle color** | Fill color of the session box (alpha controls transparency). |
| **Show middle line** | Draw horizontal midline between session high and low. |
| **Draw historical** | If enabled, keeps drawing past sessions (up to a capped history); if disabled, only the latest completed session is shown for history plus the active one. |
| **Extend lines** | Extend high, low, and (if enabled) midline past the session end using extension color/style. |

Default windows (illustrative; change to match your market and timezone):

- **Asia:** 01:00–04:00  
- **London:** 07:00–10:00  
- **NY:** 13:00–16:00  

## Repository layout

```
TNSession.slnx          # Solution entry
TNSession/
  TNSession.csproj      # Indicator project
  TNSession.cs
dist/                   # Pre-built Release binaries for Git
  TNSession.dll
  TNSession.deps.json
```

## License / attribution

Source file header references **QUANTOWER LLC** sample / API usage. Use and distribution must comply with Quantower’s terms and your license for the trading platform.

## Links

- Repository: [https://github.com/3csoft/TNSession](https://github.com/3csoft/TNSession)
