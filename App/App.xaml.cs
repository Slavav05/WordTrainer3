using System;
using System.IO;
using System.Threading;
using System.Windows;

namespace WordTrainer;

public partial class App : Application
{
    private Mutex? instance;
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        try
        {
            if (e.Args.Length == 2 && e.Args[0] == "--report")
            {
                ShutdownMode = ShutdownMode.OnExplicitShutdown;
                string reports = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "WordTrainerCourse", "Reports");
                string result = ReportDocument.Create(Path.GetFullPath(e.Args[1]), reports, ReportImages.Create);
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("explorer.exe",
                    $"/select,\"{result}\"") { UseShellExecute = true });
                Shutdown(0);
                return;
            }
            if (e.Args.Length == 2 && e.Args[0] == "--report-images")
            {
                ShutdownMode = ShutdownMode.OnExplicitShutdown;
                ReportImages.Create(Path.GetFullPath(e.Args[1]));
                Shutdown(0);
                return;
            }
            instance = new Mutex(true, @"Local\WordTrainerCoursework", out bool first);
            if (!first)
            {
                MessageBox.Show("Тренажёр уже открыт.");
                Shutdown();
                return;
            }
            var directory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "WordTrainerCourse");
            new MainWindow(new JsonProgressStore(Path.Combine(directory, "progress.json"))).Show();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Не удалось открыть тренажёр", MessageBoxButton.OK, MessageBoxImage.Error);
            Shutdown(1);
        }
    }
    protected override void OnExit(ExitEventArgs e)
    {
        instance?.Dispose();
        base.OnExit(e);
    }
}
