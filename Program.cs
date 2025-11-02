using Gtk;
using System;

class Program
{
    [STAThread]
    public static void Main(string[] args)
    {
        Application.Init();

        var mainWindow = new MainWindow();
        mainWindow.ShowAll();

        Application.Run();
    }
}
