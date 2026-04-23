# FanWatcher

FanWatcher is a small Windows desktop app for viewing motherboard fan headers, RPM, control percentage, and board telemetry in one place.

It was built around an ASUS `B650M-AYW WIFI` system and currently maps these header identifiers:

- `/lpc/nct6799d/fan/0` -> `CHA_FAN1`
- `/lpc/nct6799d/fan/1` -> `CPU_FAN`
- `/lpc/nct6799d/fan/2` -> `CHA_FAN2`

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

- Fan header names are currently mapped for the ASUS `B650M-AYW WIFI` board.
- If your board uses different sensor identifiers, update the `HeaderNames` map in [Form1.cs](Form1.cs).
- If the app cannot see motherboard fan data, it writes diagnostics files to the Desktop.
- `Start %` and `Stop %` are shown as `N/A` in standalone mode because those values are not exposed by hardware telemetry.

## Third-Party Components

This repository includes `lib/LibreHardwareMonitorLib.dll` for sensor access at build and runtime.

- Project: [LibreHardwareMonitor](https://github.com/LibreHardwareMonitor/LibreHardwareMonitor)
- License: MPL-2.0

See [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md) for details.
