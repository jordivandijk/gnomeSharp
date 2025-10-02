using GnomeProjectTemplate.Models;

namespace GnomeProjectTemplate.Services;


/// <summary>
///  Dummy service to load settings, you should replace it with your own.
///  Try looking into Glib.Settings :)
/// </summary>
public static class SettingService
{
    public static AppSettings LoadSetting()
    {
        return new AppSettings();
    }
}