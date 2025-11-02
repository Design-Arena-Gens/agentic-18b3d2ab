using Gtk;
using System;

public class MainWindow : Window
{
    private SensorPanel leftPanel;
    private SensorPanel bottomLeftPanel;
    private SensorPanel bottomRightPanel;
    private ChartTabs chartTabs;

    public MainWindow() : base("Sensor Monitor")
    {
        SetDefaultSize(1200, 800);
        SetPosition(WindowPosition.Center);
        DeleteEvent += OnDeleteEvent;

        // Main vertical box
        var mainVBox = new VBox(false, 0);

        // Create menu bar
        var menuBar = CreateMenuBar();
        mainVBox.PackStart(menuBar, false, false, 0);

        // Create main content area with HPaned
        var hPaned = new HPaned();

        // Left sensor panel
        leftPanel = new SensorPanel("Левая панель датчиков");
        leftPanel.AddSensor("Температура CPU", "45.2 °C");
        leftPanel.AddSensor("Температура GPU", "52.8 °C");
        leftPanel.AddSensor("Использование RAM", "8.4 GB");
        leftPanel.AddSensor("Скорость вентилятора", "1850 RPM");
        leftPanel.SetSizeRequest(250, -1);

        hPaned.Pack1(leftPanel, false, false);

        // Right side: VPaned with charts on top and bottom panels below
        var vPaned = new VPaned();

        // Chart tabs in the center
        chartTabs = new ChartTabs();
        vPaned.Pack1(chartTabs, true, true);

        // Bottom double panel
        var bottomHBox = new HBox(true, 5);
        bottomHBox.SetSizeRequest(-1, 150);

        bottomLeftPanel = new SensorPanel("Нижняя панель (Лево)");
        bottomLeftPanel.AddSensor("Напряжение", "12.1 V");
        bottomLeftPanel.AddSensor("Ток", "3.2 A");

        bottomRightPanel = new SensorPanel("Нижняя панель (Право)");
        bottomRightPanel.AddSensor("Мощность", "38.7 W");
        bottomRightPanel.AddSensor("Частота", "3.6 GHz");

        bottomHBox.PackStart(bottomLeftPanel, true, true, 0);
        bottomHBox.PackStart(bottomRightPanel, true, true, 0);

        vPaned.Pack2(bottomHBox, false, false);

        hPaned.Pack2(vPaned, true, true);

        mainVBox.PackStart(hPaned, true, true, 0);

        Add(mainVBox);

        // Start updating sensor data
        GLib.Timeout.Add(1000, UpdateSensorData);
    }

    private MenuBar CreateMenuBar()
    {
        var menuBar = new MenuBar();

        // File menu
        var fileMenu = new Menu();
        var fileMenuItem = new MenuItem("Файл");
        fileMenuItem.Submenu = fileMenu;

        var openItem = new MenuItem("Открыть");
        openItem.Activated += (s, e) => ShowMessage("Открыть файл");
        fileMenu.Append(openItem);

        var saveItem = new MenuItem("Сохранить");
        saveItem.Activated += (s, e) => ShowMessage("Сохранить данные");
        fileMenu.Append(saveItem);

        fileMenu.Append(new SeparatorMenuItem());

        var exitItem = new MenuItem("Выход");
        exitItem.Activated += (s, e) => Application.Quit();
        fileMenu.Append(exitItem);

        menuBar.Append(fileMenuItem);

        // View menu
        var viewMenu = new Menu();
        var viewMenuItem = new MenuItem("Вид");
        viewMenuItem.Submenu = viewMenu;

        var refreshItem = new MenuItem("Обновить");
        refreshItem.Activated += (s, e) => chartTabs.RefreshCharts();
        viewMenu.Append(refreshItem);

        var fullscreenItem = new MenuItem("Полноэкранный режим");
        fullscreenItem.Activated += (s, e) => Fullscreen();
        viewMenu.Append(fullscreenItem);

        menuBar.Append(viewMenuItem);

        // Help menu
        var helpMenu = new Menu();
        var helpMenuItem = new MenuItem("Справка");
        helpMenuItem.Submenu = helpMenu;

        var aboutItem = new MenuItem("О программе");
        aboutItem.Activated += (s, e) => ShowAbout();
        helpMenu.Append(aboutItem);

        menuBar.Append(helpMenuItem);

        return menuBar;
    }

    private bool UpdateSensorData()
    {
        var random = new Random();

        // Update left panel
        leftPanel.UpdateSensor(0, $"{(40 + random.NextDouble() * 20):F1} °C");
        leftPanel.UpdateSensor(1, $"{(45 + random.NextDouble() * 25):F1} °C");
        leftPanel.UpdateSensor(2, $"{(6 + random.NextDouble() * 4):F1} GB");
        leftPanel.UpdateSensor(3, $"{(1500 + random.Next(0, 800))} RPM");

        // Update bottom panels
        bottomLeftPanel.UpdateSensor(0, $"{(11.8 + random.NextDouble() * 0.6):F1} V");
        bottomLeftPanel.UpdateSensor(1, $"{(2.8 + random.NextDouble() * 1.0):F1} A");

        bottomRightPanel.UpdateSensor(0, $"{(30 + random.NextDouble() * 20):F1} W");
        bottomRightPanel.UpdateSensor(1, $"{(3.2 + random.NextDouble() * 0.8):F1} GHz");

        // Update charts
        chartTabs.AddDataPoint(40 + random.NextDouble() * 20,
                                45 + random.NextDouble() * 25,
                                (6 + random.NextDouble() * 4) / 16 * 100);

        return true;
    }

    private void ShowMessage(string message)
    {
        var dialog = new MessageDialog(this, DialogFlags.Modal, MessageType.Info,
            ButtonsType.Ok, message);
        dialog.Run();
        dialog.Destroy();
    }

    private void ShowAbout()
    {
        var dialog = new AboutDialog
        {
            ProgramName = "Sensor Monitor",
            Version = "1.0.0",
            Comments = "Мониторинг датчиков с графиками",
            Copyright = "© 2025",
            Authors = new[] { "Developer" }
        };
        dialog.Run();
        dialog.Destroy();
    }

    private void OnDeleteEvent(object sender, DeleteEventArgs args)
    {
        Application.Quit();
    }
}
