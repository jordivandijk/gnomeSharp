using Gtk;
using GnomeProjectTemplate.Widgets;
using GnomeProjectTemplate.Services;

namespace GnomeProjectTemplate;

internal static class Program
{
    static void Main(string[] args)
    {
        const string version = "1.0.0";
        var settings = SettingService.LoadSetting();

        Application.Init();
        
        // Create mMin window
        var window = new MainWindow(settings, version);
        
        Application.Run();
    }
}