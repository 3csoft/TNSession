# TNSession — Session Indicator for Quantower

A Quantower **indicator** that highlights **Asia**, **London**, and **New York** intraday sessions on the price chart. For each session it draws a semi-transparent box between the session high and low, optional **midline**, and optional **extensions** of high, low, and midline beyond the session end (for a configurable number of hours).

The indicator appears in Quantower under the name **Session Indicator - Fixed Extension**.

## Requirements

- **Quantower** with scripting support (indicator host).
- **.NET 8 SDK** (project targets `net8.0`).
- **`TradingPlatform.BusinessLayer.dll`** from your Quantower installation (used at compile time only; see [Installation](#installation)).

## Installation

### 1. Clone the repository

```bash
git clone https://github.com/3csoft/TNSession.git
cd TNSession
```

### 2. Point the project at your Quantower installation

Edit `TNSession/TNSession.csproj` and update paths to match **your** Quantower version and folder:

1. **`TradingPlatform.BusinessLayer` reference** — set `HintPath` to the `TradingPlatform.BusinessLayer.dll` file under your platform’s `bin` folder, for example:

   `...\TradingPlatform\v1.x.x\bin\TradingPlatform.BusinessLayer.dll`

2. **`OutputPath` (Debug and Release)** — set both to your user **Indicators** script folder for this indicator, for example:

   `...\Settings\Scripts\Indicators\TNSession`

   Quantower loads indicators from under `Settings\Scripts\Indicators\`. Using a subfolder named `TNSession` keeps outputs isolated.

The repository ships with example paths (`C:\AMP Quantower\TradingPlatform\v1.144.4\...`). Replace them entirely if your install differs.

### 3. Build

Open `TNSession.slnx` in Visual Studio or build from the CLI:

```bash
dotnet build TNSession/TNSession.csproj -c Release
```

Ensure the build output lands in the `OutputPath` you configured (or copy `TNSession.dll` and any required files manually into `Settings\Scripts\Indicators\TNSession`).

### 4. Reload in Quantower

Restart Quantower or refresh scripts (per your version’s workflow), then add the indicator from the indicators list.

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
  TNSession.csproj      # SDK-style project (indicator)
  TNSession.cs          # Indicator implementation
```

## License / attribution

Source file header references **QUANTOWER LLC** sample / API usage. Use and distribution must comply with Quantower’s terms and your license for the trading platform.

## Links

- Repository: [https://github.com/3csoft/TNSession](https://github.com/3csoft/TNSession)
