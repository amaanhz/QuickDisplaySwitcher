using System.Diagnostics;

namespace DisplaySwitcher;

internal static class Program
{
    /// <summary>
    ///     The main entry point for the application.
    /// </summary>
    [STAThread]
    private static void Main()
    {
        // To customize application configuration such as set high DPI settings or default font,
        // see https://aka.ms/applicationconfiguration.
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        ApplicationConfiguration.Initialize();
        Application.Run(new SystemTrayApplicationContext());
    }
}

public class SystemTrayApplicationContext : ApplicationContext
{
    private readonly NotifyIcon trayIcon;

    public SystemTrayApplicationContext()
    {
        // Initialize Tray Icon
        trayIcon = new NotifyIcon
        {
            Icon = Resources.Icon,
            ContextMenuStrip = new ContextMenuStrip
            {
                Items =
                {
                    new ToolStripMenuItem("Duplicate Screens", null, SwitchScreenType("clone")),
                    new ToolStripMenuItem("Extend Screens", null, SwitchScreenType("extend")),
                    new ToolStripMenuItem("Exit", null, Exit)
                }
            },
            Visible = true
        };
    }

    private EventHandler SwitchScreenType(string type)
    {
        return (_, _) =>
        {
            var process = new Process();
            var startInfo = new ProcessStartInfo();
            startInfo.WindowStyle = ProcessWindowStyle.Hidden;
            startInfo.FileName = "cmd.exe";
            startInfo.Arguments = "/C start /MIN C:\\Windows\\System32\\DisplaySwitch.exe /" + type;
            process.StartInfo = startInfo;
            process.Start();
        };
    }

    private void Exit(object sender, EventArgs e)
    {
        // Hide tray icon, otherwise it will remain shown until user mouses over it
        trayIcon.Visible = false;

        Application.Exit();
    }
}