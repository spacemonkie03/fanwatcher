namespace FanWatcher;

static class Program
{
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    [System.Runtime.Versioning.SupportedOSPlatform("windows10.0.22621.0")]
    static void Main()
    {
        if (ElevationHelper.TryRelaunchAsAdministrator())
            return;

        // To customize application configuration such as set high DPI settings or default font,
        // see https://aka.ms/applicationconfiguration.
        ApplicationConfiguration.Initialize();
        Application.Run(new Form1());
    }
}
