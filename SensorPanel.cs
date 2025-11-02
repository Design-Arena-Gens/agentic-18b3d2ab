using Gtk;
using System.Collections.Generic;

public class SensorPanel : Frame
{
    private List<Label> sensorValueLabels;
    private VBox vbox;

    public SensorPanel(string title) : base(title)
    {
        sensorValueLabels = new List<Label>();

        vbox = new VBox(false, 5);
        vbox.BorderWidth = 10;

        Add(vbox);
    }

    public void AddSensor(string name, string initialValue)
    {
        var hbox = new HBox(false, 10);

        var nameLabel = new Label(name + ":");
        nameLabel.SetAlignment(0, 0.5f);
        nameLabel.WidthRequest = 150;

        var valueLabel = new Label(initialValue);
        valueLabel.SetAlignment(0, 0.5f);
        valueLabel.ModifyFont(Pango.FontDescription.FromString("Bold 10"));

        sensorValueLabels.Add(valueLabel);

        hbox.PackStart(nameLabel, false, false, 0);
        hbox.PackStart(valueLabel, true, true, 0);

        vbox.PackStart(hbox, false, false, 0);
    }

    public void UpdateSensor(int index, string newValue)
    {
        if (index >= 0 && index < sensorValueLabels.Count)
        {
            sensorValueLabels[index].Text = newValue;
        }
    }
}
