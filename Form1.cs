using System.ComponentModel;
using System.Globalization;
using System.Security.Principal;
using System.Runtime.Versioning;
using System.Text;
using LibreHardwareMonitor.Hardware;
using LibreHardwareMonitor.PawnIo;

namespace FanWatcher;

[SupportedOSPlatform("windows10.0.22621.0")]
public partial class Form1 : Form
{
    private readonly BindingList<FanDisplayRow> _fanRows = new();
    private readonly BindingList<BoardTelemetryRow> _temperatureRows = new();
    private readonly BindingList<BoardTelemetryRow> _voltageRows = new();
    private readonly Dictionary<string, FanStats> _statsByIdentifier = new(StringComparer.OrdinalIgnoreCase);
    private static readonly Dictionary<string, string> HeaderNames = new(StringComparer.OrdinalIgnoreCase)
    {
        ["/lpc/nct6799d/fan/0"] = "CHA_FAN1",
        ["/lpc/nct6799d/control/0"] = "CHA_FAN1",
        ["/lpc/nct6799d/fan/1"] = "CPU_FAN",
        ["/lpc/nct6799d/control/1"] = "CPU_FAN",
        ["/lpc/nct6799d/fan/2"] = "CHA_FAN2",
        ["/lpc/nct6799d/control/2"] = "CHA_FAN2"
    };
    private bool _lhmOpened;
    private string _lastDiagnosticsPath = string.Empty;
    private readonly Computer _computer = new()
    {
        IsMotherboardEnabled = true,
        IsCpuEnabled = true,
        IsGpuEnabled = true,
        IsControllerEnabled = true,
        IsStorageEnabled = false,
        IsMemoryEnabled = false,
        IsNetworkEnabled = false,
        IsBatteryEnabled = false,
        IsPsuEnabled = false
    };

    public Form1()
    {
        InitializeComponent();

        fanGrid.DataSource = _fanRows;
        temperatureGrid.DataSource = _temperatureRows;
        voltageGrid.DataSource = _voltageRows;

        ConfigureFanGrid();
        ConfigureTelemetryGrid(temperatureGrid);
        ConfigureTelemetryGrid(voltageGrid);
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        refreshTimer.Start();
        RefreshSnapshot();
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        refreshTimer.Stop();
        _computer.Close();
        base.OnFormClosed(e);
    }

    private void ConfigureFanGrid()
    {
        fanGrid.AutoGenerateColumns = true;

        ConfigureColumn(fanGrid, nameof(FanDisplayRow.Identifier), visible: false);
        ConfigureColumn(fanGrid, nameof(FanDisplayRow.DisplayName), "Fan", 105);
        ConfigureColumn(fanGrid, nameof(FanDisplayRow.CurrentRpm), "Current RPM", 75);
        ConfigureColumn(fanGrid, nameof(FanDisplayRow.MinSeenRpm), "Min RPM", 70);
        ConfigureColumn(fanGrid, nameof(FanDisplayRow.MaxSeenRpm), "Max RPM", 70);
        ConfigureColumn(fanGrid, nameof(FanDisplayRow.ControlPercent), "Control %", 68);
        ConfigureColumn(fanGrid, nameof(FanDisplayRow.StartPercent), "Start %", 60);
        ConfigureColumn(fanGrid, nameof(FanDisplayRow.StopPercent), "Stop %", 60);
        ConfigureColumn(fanGrid, nameof(FanDisplayRow.SensorPath), "Sensor Path", 165);
        ConfigureColumn(fanGrid, nameof(FanDisplayRow.ControlPath), "Control Path", 165);
    }

    private void ConfigureTelemetryGrid(DataGridView grid)
    {
        grid.AutoGenerateColumns = true;
        ConfigureColumn(grid, nameof(BoardTelemetryRow.DisplayName), "Sensor", 115);
        ConfigureColumn(grid, nameof(BoardTelemetryRow.CurrentValue), "Current", 65);
        ConfigureColumn(grid, nameof(BoardTelemetryRow.SensorPath), "Sensor Path", 170);
    }

    private static void ConfigureColumn(DataGridView grid, string name, string? headerText = null, float? fillWeight = null, bool visible = true)
    {
        if (grid.Columns[name] is not DataGridViewColumn column)
            return;

        column.Visible = visible;

        if (!string.IsNullOrWhiteSpace(headerText))
            column.HeaderText = headerText;

        if (fillWeight.HasValue)
            column.FillWeight = fillWeight.Value;
    }

    private void RefreshSnapshot()
    {
        try
        {
            if (TryRefreshViaLibreHardwareMonitor(out var lhmMessage))
            {
                statusLabel.Text = lhmMessage;
                return;
            }

            statusLabel.Text = BuildNoDataStatusMessage();
        }
        catch (UnauthorizedAccessException)
        {
            WriteDiagnosticsErrorReport("UnauthorizedAccessException", null);
            statusLabel.Text = "Access denied. Restart FanWatcher and accept the administrator prompt.";
        }
        catch (Exception ex)
        {
            WriteDiagnosticsErrorReport("Unhandled refresh failure", ex);
            statusLabel.Text = $"Refresh failed: {ex.Message}";
        }
    }

    private bool TryRefreshViaLibreHardwareMonitor(out string statusMessage)
    {
        statusMessage = string.Empty;

        try
        {
            if (!_lhmOpened)
            {
                _computer.Open();
                _lhmOpened = true;
            }

            _computer.Accept(new UpdateVisitor());

            var fanEntries = new List<FanDisplayRow>();
            var temperatureEntries = new List<BoardTelemetryRow>();
            var voltageEntries = new List<BoardTelemetryRow>();
            var hardwareSnapshots = new List<HardwareSnapshot>();

            foreach (var hardware in _computer.Hardware.Where(hardware => hardware.HardwareType == HardwareType.Motherboard))
            {
                CollectMotherboardHardware(hardware, fanEntries, temperatureEntries, voltageEntries, hardwareSnapshots);
            }

            if (fanEntries.Count == 0 && temperatureEntries.Count == 0 && voltageEntries.Count == 0)
            {
                WriteDiagnosticsReport(hardwareSnapshots);
                return false;
            }

            ApplyRows(_fanRows, fanEntries);
            ApplyRows(_temperatureRows, temperatureEntries);
            ApplyRows(_voltageRows, voltageEntries);

            hintLabel.Text = "Standalone motherboard view powered directly by LibreHardwareMonitor. Showing active fan headers plus exposed motherboard temperatures and voltages.";
            statusMessage =
                $"Updated {DateTime.Now:T} | Active fans: {fanEntries.Count} | Temps: {temperatureEntries.Count} | Voltages: {voltageEntries.Count}";
            return true;
        }
        catch (UnauthorizedAccessException)
        {
            throw;
        }
        catch (Exception ex)
        {
            WriteDiagnosticsErrorReport("LibreHardwareMonitor refresh failure", ex);
            return false;
        }
    }

    private void CollectMotherboardHardware(
        IHardware hardware,
        List<FanDisplayRow> fanEntries,
        List<BoardTelemetryRow> temperatureEntries,
        List<BoardTelemetryRow> voltageEntries,
        List<HardwareSnapshot> hardwareSnapshots)
    {
        hardware.Update();

        hardwareSnapshots.Add(new HardwareSnapshot(
            hardware.Name,
            hardware.HardwareType.ToString(),
            hardware.Identifier.ToString(),
            hardware.Sensors.Select(sensor => new SensorSnapshot(
                sensor.Name,
                sensor.SensorType.ToString(),
                sensor.Value,
                sensor.Identifier.ToString())).ToList()));

        var sensors = hardware.Sensors
            .Where(sensor => sensor.Identifier.ToString().StartsWith("/lpc/", StringComparison.OrdinalIgnoreCase))
            .ToArray();

        var controlSensors = sensors.Where(sensor => sensor.SensorType == SensorType.Control).ToArray();

        foreach (var fanSensor in sensors.Where(sensor => sensor.SensorType == SensorType.Fan))
        {
            if ((fanSensor.Value ?? 0) <= 0)
                continue;

            var controlSensor = MatchControlSensor(fanSensor.Identifier.ToString(), controlSensors);
            var stats = GetStats(fanSensor.Identifier.ToString());
            stats.Update(fanSensor.Value);

            fanEntries.Add(new FanDisplayRow
            {
                Identifier = fanSensor.Identifier.ToString(),
                DisplayName = ResolveFanName(fanSensor.Identifier.ToString(), fanSensor.Name, controlSensor?.Identifier.ToString()),
                CurrentRpm = FormatWholeNumber(fanSensor.Value),
                MinSeenRpm = FormatWholeNumber(stats.MinSeenRpm),
                MaxSeenRpm = FormatWholeNumber(stats.MaxSeenRpm),
                ControlPercent = FormatPercent(controlSensor?.Value),
                StartPercent = "N/A",
                StopPercent = "N/A",
                SensorPath = fanSensor.Identifier.ToString(),
                ControlPath = controlSensor?.Identifier.ToString() ?? "Not paired"
            });
        }

        foreach (var sensor in sensors.Where(sensor => sensor.SensorType == SensorType.Temperature))
        {
            temperatureEntries.Add(new BoardTelemetryRow
            {
                DisplayName = sensor.Name,
                CurrentValue = FormatMeasurement(sensor.Value, " C"),
                SensorPath = sensor.Identifier.ToString()
            });
        }

        foreach (var sensor in sensors.Where(sensor => sensor.SensorType == SensorType.Voltage))
        {
            voltageEntries.Add(new BoardTelemetryRow
            {
                DisplayName = sensor.Name,
                CurrentValue = FormatMeasurement(sensor.Value, " V"),
                SensorPath = sensor.Identifier.ToString()
            });
        }

        foreach (var subHardware in hardware.SubHardware)
            CollectMotherboardHardware(subHardware, fanEntries, temperatureEntries, voltageEntries, hardwareSnapshots);
    }

    private static ISensor? MatchControlSensor(string fanIdentifier, IEnumerable<ISensor> candidates)
    {
        var directControlId = fanIdentifier.Replace("/fan/", "/control/", StringComparison.OrdinalIgnoreCase);
        return candidates.FirstOrDefault(candidate => candidate.Identifier.ToString().Equals(directControlId, StringComparison.OrdinalIgnoreCase))
            ?? candidates.FirstOrDefault(candidate => ExtractSensorIndex(candidate.Identifier.ToString()) == ExtractSensorIndex(fanIdentifier));
    }

    private string ResolveFanName(string fanIdentifier, string fallbackName, string? controlIdentifier)
    {
        if (HeaderNames.TryGetValue(fanIdentifier, out var headerName))
            return headerName;

        if (!string.IsNullOrWhiteSpace(controlIdentifier) && HeaderNames.TryGetValue(controlIdentifier, out headerName))
            return headerName;

        return BeautifyFanName(fallbackName, fanIdentifier);
    }

    private static string BeautifyFanName(string value, string? identifier = null)
    {
        if (!string.IsNullOrWhiteSpace(identifier) && HeaderNames.TryGetValue(identifier, out var headerName))
            return headerName;

        if (HeaderNames.TryGetValue(value, out headerName))
            return headerName;

        return value.Replace('_', ' ');
    }

    private FanStats GetStats(string identifier)
    {
        if (!_statsByIdentifier.TryGetValue(identifier, out var stats))
        {
            stats = new FanStats();
            _statsByIdentifier[identifier] = stats;
        }

        return stats;
    }

    private static int? ExtractSensorIndex(string identifier)
    {
        var tail = identifier.Split('/').LastOrDefault();
        return int.TryParse(tail, NumberStyles.Integer, CultureInfo.InvariantCulture, out var index) ? index : null;
    }

    private static string FormatWholeNumber(float? value)
    {
        return value.HasValue ? Math.Round(value.Value).ToString(CultureInfo.InvariantCulture) : "N/A";
    }

    private static string FormatPercent(float? value)
    {
        return value.HasValue ? $"{Math.Round(value.Value):0}%" : "N/A";
    }

    private static string FormatMeasurement(float? value, string unitSuffix)
    {
        return value.HasValue
            ? $"{value.Value.ToString("0.###", CultureInfo.InvariantCulture)}{unitSuffix}"
            : "N/A";
    }

    private static void ApplyRows<T>(BindingList<T> target, IEnumerable<T> items)
    {
        target.RaiseListChangedEvents = false;
        target.Clear();

        foreach (var item in items)
            target.Add(item);

        target.RaiseListChangedEvents = true;
        target.ResetBindings();
    }

    private string BuildNoDataStatusMessage()
    {
        var elevated = ElevationHelper.IsRunningAsAdministrator() ? "yes" : "no";
        var pawnIo = PawnIo.IsInstalled ? $"yes ({PawnIo.Version})" : "no";
        var diagnosticsNote = string.IsNullOrWhiteSpace(_lastDiagnosticsPath)
            ? string.Empty
            : $" Diagnostics: {_lastDiagnosticsPath}";

        return $"No motherboard fan data detected. Elevated: {elevated}. PawnIO installed: {pawnIo}.{diagnosticsNote}";
    }

    private void WriteDiagnosticsReport(IEnumerable<HardwareSnapshot> hardwareSnapshots)
    {
        try
        {
            var desktop = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
            var reportPath = Path.Combine(desktop, "fanwatcher-diagnostics.txt");
            var builder = new StringBuilder();

            builder.AppendLine($"Timestamp: {DateTime.Now:O}");
            builder.AppendLine($"Elevated: {ElevationHelper.IsRunningAsAdministrator()}");
            builder.AppendLine($"PawnIO Installed: {PawnIo.IsInstalled}");
            builder.AppendLine($"PawnIO Version: {PawnIo.Version}");
            builder.AppendLine();

            foreach (var hardware in hardwareSnapshots)
            {
                builder.AppendLine($"Hardware: {hardware.HardwareType} | {hardware.Name} | {hardware.Identifier}");

                foreach (var sensor in hardware.Sensors)
                    builder.AppendLine($"  Sensor: {sensor.SensorType} | {sensor.Name} | {sensor.Value} | {sensor.Identifier}");

                builder.AppendLine();
            }

            File.WriteAllText(reportPath, builder.ToString());
            _lastDiagnosticsPath = reportPath;
        }
        catch
        {
            _lastDiagnosticsPath = string.Empty;
        }
    }

    private void WriteDiagnosticsErrorReport(string context, Exception? exception)
    {
        try
        {
            var desktop = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
            var reportPath = Path.Combine(desktop, "fanwatcher-diagnostics-error.txt");
            var builder = new StringBuilder();

            builder.AppendLine($"Timestamp: {DateTime.Now:O}");
            builder.AppendLine($"Context: {context}");
            builder.AppendLine($"Elevated: {ElevationHelper.IsRunningAsAdministrator()}");
            builder.AppendLine($"PawnIO Installed: {PawnIo.IsInstalled}");
            builder.AppendLine($"PawnIO Version: {PawnIo.Version}");
            builder.AppendLine();

            if (exception != null)
                builder.AppendLine(exception.ToString());

            File.WriteAllText(reportPath, builder.ToString());
            _lastDiagnosticsPath = reportPath;
        }
        catch
        {
            _lastDiagnosticsPath = string.Empty;
        }
    }

    private void refreshButton_Click(object sender, EventArgs e)
    {
        RefreshSnapshot();
    }

    private void refreshTimer_Tick(object sender, EventArgs e)
    {
        RefreshSnapshot();
    }
}

public sealed class FanDisplayRow
{
    public string Identifier { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string CurrentRpm { get; set; } = string.Empty;
    public string MinSeenRpm { get; set; } = string.Empty;
    public string MaxSeenRpm { get; set; } = string.Empty;
    public string ControlPercent { get; set; } = string.Empty;
    public string StartPercent { get; set; } = string.Empty;
    public string StopPercent { get; set; } = string.Empty;
    public string SensorPath { get; set; } = string.Empty;
    public string ControlPath { get; set; } = string.Empty;
}

public sealed class BoardTelemetryRow
{
    public string DisplayName { get; set; } = string.Empty;
    public string CurrentValue { get; set; } = string.Empty;
    public string SensorPath { get; set; } = string.Empty;
}

public sealed class FanStats
{
    public float? MinSeenRpm { get; private set; }
    public float? MaxSeenRpm { get; private set; }

    public void Update(float? rpm)
    {
        if (!rpm.HasValue)
            return;

        MinSeenRpm = !MinSeenRpm.HasValue ? rpm : Math.Min(MinSeenRpm.Value, rpm.Value);
        MaxSeenRpm = !MaxSeenRpm.HasValue ? rpm : Math.Max(MaxSeenRpm.Value, rpm.Value);
    }
}

internal static class ElevationHelper
{
    public static bool IsRunningAsAdministrator()
    {
        using WindowsIdentity identity = WindowsIdentity.GetCurrent();
        WindowsPrincipal principal = new(identity);
        return principal.IsInRole(WindowsBuiltInRole.Administrator);
    }

    public static bool TryRelaunchAsAdministrator()
    {
        if (IsRunningAsAdministrator())
            return false;

        try
        {
            var processStartInfo = new System.Diagnostics.ProcessStartInfo
            {
                FileName = Application.ExecutablePath,
                UseShellExecute = true,
                Verb = "runas",
                WorkingDirectory = AppContext.BaseDirectory
            };

            System.Diagnostics.Process.Start(processStartInfo);
            return true;
        }
        catch (Win32Exception)
        {
            return false;
        }
    }
}

internal sealed record HardwareSnapshot(string Name, string HardwareType, string Identifier, IReadOnlyList<SensorSnapshot> Sensors);

internal sealed record SensorSnapshot(string Name, string SensorType, float? Value, string Identifier);

internal sealed class UpdateVisitor : IVisitor
{
    public void VisitComputer(IComputer computer)
    {
        computer.Traverse(this);
    }

    public void VisitHardware(IHardware hardware)
    {
        hardware.Update();
        foreach (var subHardware in hardware.SubHardware)
            subHardware.Accept(this);
    }

    public void VisitParameter(IParameter parameter) { }

    public void VisitSensor(ISensor sensor) { }
}
