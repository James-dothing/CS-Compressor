using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Windows;
using System.IO;

namespace CsCompressor;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    private void ApplicationExit(object sender, ExitEventArgs e)
    {
        FFmpegAPI.AbortFFmpeg(); //
        ProcessAPI.AbortCurrentAsyncProcess();
    }
    // protected override void OnExit(ExitEventArgs e)
    // {
    //     File.WriteAllText(
    //         Path.Combine(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "CSCompressor"), "wpf-exit.txt"),
    //         "Application exited Successfully without any memory leak!"
    //     );

    //     base.OnExit(e);
    // }
}

