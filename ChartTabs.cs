using Gtk;
using OxyPlot;
using OxyPlot.Series;
using OxyPlot.Axes;
using OxyPlot.GtkSharp;
using System;
using System.Collections.Generic;

public class ChartTabs : Notebook
{
    private PlotView cpuPlotView;
    private PlotView gpuPlotView;
    private PlotView ramPlotView;

    private PlotModel cpuModel;
    private PlotModel gpuModel;
    private PlotModel ramModel;

    private LineSeries cpuSeries;
    private LineSeries gpuSeries;
    private LineSeries ramSeries;

    private int dataPoints = 0;
    private const int MaxDataPoints = 60;

    public ChartTabs()
    {
        // Tab 1: CPU Temperature
        cpuModel = CreatePlotModel("График температуры CPU", "°C");
        cpuSeries = new LineSeries
        {
            Title = "CPU",
            Color = OxyColors.Red,
            StrokeThickness = 2,
            MarkerType = MarkerType.Circle,
            MarkerSize = 3
        };
        cpuModel.Series.Add(cpuSeries);
        cpuPlotView = new PlotView { Model = cpuModel };

        var cpuLabel = new Label("CPU Температура");
        AppendPage(cpuPlotView, cpuLabel);

        // Tab 2: GPU Temperature
        gpuModel = CreatePlotModel("График температуры GPU", "°C");
        gpuSeries = new LineSeries
        {
            Title = "GPU",
            Color = OxyColors.Blue,
            StrokeThickness = 2,
            MarkerType = MarkerType.Circle,
            MarkerSize = 3
        };
        gpuModel.Series.Add(gpuSeries);
        gpuPlotView = new PlotView { Model = gpuModel };

        var gpuLabel = new Label("GPU Температура");
        AppendPage(gpuPlotView, gpuLabel);

        // Tab 3: RAM Usage
        ramModel = CreatePlotModel("График использования памяти", "%");
        ramSeries = new LineSeries
        {
            Title = "RAM",
            Color = OxyColors.Green,
            StrokeThickness = 2,
            MarkerType = MarkerType.Circle,
            MarkerSize = 3
        };
        ramModel.Series.Add(ramSeries);
        ramPlotView = new PlotView { Model = ramModel };

        var ramLabel = new Label("RAM Использование");
        AppendPage(ramPlotView, ramLabel);
    }

    private PlotModel CreatePlotModel(string title, string yAxisUnit)
    {
        var model = new PlotModel
        {
            Title = title,
            Background = OxyColors.White
        };

        model.Axes.Add(new LinearAxis
        {
            Position = AxisPosition.Bottom,
            Title = "Время (сек)",
            MajorGridlineStyle = LineStyle.Solid,
            MinorGridlineStyle = LineStyle.Dot,
            MajorGridlineColor = OxyColor.FromRgb(230, 230, 230),
            MinorGridlineColor = OxyColor.FromRgb(245, 245, 245)
        });

        model.Axes.Add(new LinearAxis
        {
            Position = AxisPosition.Left,
            Title = yAxisUnit,
            MajorGridlineStyle = LineStyle.Solid,
            MinorGridlineStyle = LineStyle.Dot,
            MajorGridlineColor = OxyColor.FromRgb(230, 230, 230),
            MinorGridlineColor = OxyColor.FromRgb(245, 245, 245)
        });

        return model;
    }

    public void AddDataPoint(double cpuTemp, double gpuTemp, double ramUsage)
    {
        cpuSeries.Points.Add(new DataPoint(dataPoints, cpuTemp));
        gpuSeries.Points.Add(new DataPoint(dataPoints, gpuTemp));
        ramSeries.Points.Add(new DataPoint(dataPoints, ramUsage));

        // Keep only last MaxDataPoints points
        if (cpuSeries.Points.Count > MaxDataPoints)
        {
            cpuSeries.Points.RemoveAt(0);
            gpuSeries.Points.RemoveAt(0);
            ramSeries.Points.RemoveAt(0);

            // Re-index points
            for (int i = 0; i < cpuSeries.Points.Count; i++)
            {
                cpuSeries.Points[i] = new DataPoint(i, cpuSeries.Points[i].Y);
                gpuSeries.Points[i] = new DataPoint(i, gpuSeries.Points[i].Y);
                ramSeries.Points[i] = new DataPoint(i, ramSeries.Points[i].Y);
            }
            dataPoints = cpuSeries.Points.Count;
        }
        else
        {
            dataPoints++;
        }

        cpuModel.InvalidatePlot(true);
        gpuModel.InvalidatePlot(true);
        ramModel.InvalidatePlot(true);
    }

    public void RefreshCharts()
    {
        cpuModel.InvalidatePlot(true);
        gpuModel.InvalidatePlot(true);
        ramModel.InvalidatePlot(true);
    }
}
