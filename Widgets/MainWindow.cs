using GnomeProjectTemplate.Models;
using Gtk;

namespace GnomeProjectTemplate.Widgets;

/// <summary>
///  The main window of the application.
/// </summary>
public class MainWindow : Window
{
    public MainWindow(AppSettings settings, string version) 
        : base("My Gnome App")
    {
        // window basics
        SetDefaultSize(500, 500);
        
        // == HeaderBar + menu ==
        var header = new HeaderBar
        {
            Title = "My gnome app",
            ShowCloseButton = true
        };

        var menu = new MainMenu();

        // wire up events from MainMenu
        menu.AboutRequested += (s, e) => ShowAboutDialog(version);
        
        header.PackEnd(menu);
        Titlebar = header;

        // == Main content ==
        var content = new Box(Orientation.Vertical, 12) { BorderWidth = 12 };
        
        // Create content
        var btnHelloWorld = new Button("Say hello");
        btnHelloWorld.Clicked += (_, _) => ShowInfoDialog("Hello world!");
        
        // Order content
        content.PackEnd(btnHelloWorld, false, false, 0);

        // add content to window and show all
        Add(content);
        ShowAll();
    }

    // ---- Helpers ----
    private void ShowInfoDialog(string text)
    {
        using var d = new MessageDialog(this, DialogFlags.Modal, MessageType.Info, ButtonsType.Ok, text);
        d.Run();
    }
    
    private void ShowAboutDialog(string version)
    {
        ShowInfoDialog($"this is a template for a Gnome app.\n version: {version}");
    }
}