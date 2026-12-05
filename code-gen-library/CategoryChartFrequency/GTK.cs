//begin imports
using Infragistics.Controls.Charts;
using System;
using System.Collections.Generic;
using System.Globalization;
using Infragistics.Core.Graphics;
//end imports

//begin supportingTypes
// A window onto a series that keeps arriving: every tick appends one reading and drops the oldest,
// so the line scrolls without the collection growing. The chart is told about each end separately --
// an insert at the tail and a remove at the head -- which is what lets it move a chart of this size
// without rebuilding it.
//
// Five controls drive one running chart between them: start and stop, how often it ticks, how many
// points it holds, and generating a fresh set. Each is a separate entry point, so they share this one
// instance, which each asks for by name, and through it the same data and the same timer.
//
// The chart is handed in rather than looked up here: each entry point looks it up itself and passes it
// to the method that needs it.
public class CategoryChartFrequencyItem
{
    public string Label { get; set; }
    public double Value { get; set; }
}

public class CategoryChartFrequency
{
    public int Points = 100000;
    public int RefreshMilliseconds = 10;
    public bool Running = false;

    private XamCategoryChart chart;
    private List<CategoryChartFrequencyItem> data = new List<CategoryChartFrequencyItem>();
    private int index = 0;
    // The GLib timeout driving the ticks; 0 while none is scheduled.
    private uint timer;
    private Random random = new Random();

    public void Generate(XamCategoryChart target)
    {
        chart = target;
        data = new List<CategoryChartFrequencyItem>();
        var value = 100.0;
        for (var i = 0; i <= Points; i++)
        {
            value += random.NextDouble() * 4.0 - 2.0;
            var item = new CategoryChartFrequencyItem();
            item.Label = i.ToString(CultureInfo.InvariantCulture);
            item.Value = Math.Round(value);
            data.Add(item);
        }
        index = data.Count;
        chart.DataSource = data;
    }

    public void Toggle()
    {
        Running = !Running;
    }

    // What the start/stop button reads: what it will do next, so Start while the chart is still and
    // Stop while it moves.
    public string RunningText()
    {
        return Running ? "Stop" : "Start";
    }

    // The refresh interval in seconds, to the millisecond: 10 ms reads 0.010s.
    public string RefreshText()
    {
        return (RefreshMilliseconds / 1000.0).ToString("0.000", CultureInfo.InvariantCulture) + "s";
    }

    public string PointsText()
    {
        return ToShortString(Points);
    }

    // A large count to a tenth of its thousands or millions: 100000 reads 100k, 1250000 reads 1.3m.
    public string ToShortString(double largeValue)
    {
        if (largeValue >= 1000000)
        {
            return (Math.Round(largeValue / 100000, MidpointRounding.AwayFromZero) / 10).ToString(CultureInfo.InvariantCulture) + "m";
        }
        if (largeValue >= 1000)
        {
            return (Math.Round(largeValue / 100, MidpointRounding.AwayFromZero) / 10).ToString(CultureInfo.InvariantCulture) + "k";
        }
        return Math.Round(largeValue, MidpointRounding.AwayFromZero).ToString(CultureInfo.InvariantCulture);
    }

    // Restarted rather than adjusted, because the interval is fixed when the timer is created.
    public void RestartTimer(XamCategoryChart target)
    {
        StopTimer();
        chart = target;
        // Leaving the sample stops the timer, so it does not keep ticking against a chart that is gone.
        chart.Destroyed += Chart_Destroyed;
        timer = GLib.Timeout.Add((uint)RefreshMilliseconds, () =>
        {
            Tick();
            // Tick may have stopped the timer, which has removed this source already.
            return timer != 0;
        });
    }


    public void StopTimer()
    {
        if (timer != 0)
        {
            GLib.Source.Remove(timer);
            timer = 0;
        }
        if (chart != null)
        {
            chart.Destroyed -= Chart_Destroyed;
        }
    }

    private void Chart_Destroyed(object sender, EventArgs e)
    {
        StopTimer();
        Running = false;
        chart = null;
    }

    public void Stop()
    {
        Running = false;
        StopTimer();
        chart = null;
        data = new List<CategoryChartFrequencyItem>();
    }

    private void Tick()
    {
        if (!Running)
        {
            return;
        }
        if (chart == null)
        {
            return;
        }

        var previous = data[data.Count - 1];
        var arrived = new CategoryChartFrequencyItem();
        arrived.Label = (++index).ToString(CultureInfo.InvariantCulture);
        arrived.Value = previous.Value + random.NextDouble() * 4.0 - 2.0;

        var leaving = data[0];
        data.Add(arrived);
        chart.NotifyInsertItem(data, data.Count - 1, arrived);
        data.RemoveAt(0);
        chart.NotifyRemoveItem(data, 0, leaving);
    }
}
//end supportingTypes
