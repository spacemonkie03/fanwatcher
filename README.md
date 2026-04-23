# FanWatcher

FanWatcher is a small Windows desktop app for viewing motherboard fan headers, RPM, control percentage, and board telemetry in one place.

It now detects the motherboard model it is running on and applies board-specific header names when a matching board profile exists.

## What It Shows

- Active fan headers only
- Current RPM
- Session min/max RPM
- Control percentage when exposed
- Board temperatures
- Board voltages
- Sensor and control paths for debugging

## Requirements

- Windows
- Administrator rights
- `PawnIO` installed for low-level motherboard access
- .NET 10 SDK to build from source

The app will relaunch itself as administrator if needed.

## Build

```powershell
dotnet build .\FanWatcher.csproj -c Debug
```

## Run

```powershell
.\bin\Debug\net10.0-windows\FanWatcher.exe
```

## Notes

- The app detects the motherboard name through LibreHardwareMonitor and loads board profiles from [boards.json](boards.json).
- The current starter profile is for ASUS `B650M-AYW WIFI`.
- If a board profile is not available, the app falls back to the hardware sensor name or generic labels like `Header 1`, `Header 2`, and so on.
- If the app cannot see motherboard fan data, it writes diagnostics files to the Desktop.
- `Start %` and `Stop %` are shown as `N/A` in standalone mode because those values are not exposed by hardware telemetry.

## Adding a Board

Add a new entry to [boards.json](boards.json):

```json
{
  "boardNames": ["Example Board Name"],
  "matchMode": "contains",
  "sensorMappings": {
    "/lpc/chip/fan/0": "CPU_FAN",
    "/lpc/chip/control/0": "CPU_FAN"
  }
}
```

- `boardNames` can include one or more names or aliases.
- `matchMode` can be `contains` or `exact`.
- `sensorMappings` maps the raw LibreHardwareMonitor sensor path to the printed header name you want FanWatcher to show.

## Third-Party Components

This repository includes `lib/LibreHardwareMonitorLib.dll` for sensor access at build and runtime.

- Project: [LibreHardwareMonitor](https://github.com/LibreHardwareMonitor/LibreHardwareMonitor)
- License: MPL-2.0

See [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md) for details.
