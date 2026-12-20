//begin imports
using Infragistics.Controls.Charts;
using System;
using System.Diagnostics;
using Foundation;
using Infragistics.Portable;
//end imports

//begin supportingTypes
// The animation is the pie growing from nothing to full size while it turns once, stepped by a
// timer. It lives here rather than in either entry point because both of them drive the same
// animation: the sample starts it once when the view is ready, and the button stops and restarts
// it. Two items each holding their own timer would leave the button unable to stop the one that
// started on load.
//
// The chart is handed in rather than looked up here. Asking for a description resolves, where the
// sample is generated, to the field the component was assigned to -- which only means anything
// inside the component's own instance, so the entry points do the asking and pass the answer on.
public static class PieChartAnimation
{
    // The original 360 updates at 15ms describe a 5.4-second animation.
    private const double DurationMilliseconds = 5400;
    private static PieChartView chart;
    // The run-loop timer driving the ticks; null while none is scheduled.
    private static NSTimer timer;
    // Whether the chart has been in a window since the animation started. A UIView raises nothing
    // when it leaves its window, so each tick asks instead: a chart that was shown and no longer is
    // has left the sample.
    private static bool shown;
    //begin testing
    private static GlobalAnimationState animationState;
    //end testing

    public static bool Running
    {
        get { return timer != null; }
    }

    public static void Toggle(PieChartView target)
    {
        if (Running)
        {
            Stop();
        }
        else
        {
            Start(target);
        }
    }

    public static void Start(PieChartView target)
    {
        Stop();
        chart = target;
        shown = false;
        chart.StartAngle = 0;
        chart.RadiusFactor = 0.1;
        var started = Stopwatch.StartNew();
        //begin testing
        animationState = GlobalAnimationState.Instance;
        animationState.NotifyAnimationStart();
        //end testing
        timer = NSTimer.CreateRepeatingScheduledTimer(TimeSpan.FromMilliseconds(15), t => Tick(started.Elapsed.TotalMilliseconds));
    }

    public static void Stop()
    {
        if (timer != null)
        {
            timer.Invalidate();
            timer.Dispose();
            timer = null;
            //begin testing
            animationState.NotifyAnimationEnd();
            animationState = null;
            //end testing
        }
    }

    // Leaving the sample stops the animation, so the timer does not outlive the chart.
    private static void Chart_Removed()
    {
        Stop();
        chart = null;
    }

    private static void Tick(double elapsedMilliseconds)
    {
        if (chart == null)
        {
            return;
        }
        if (chart.Window != null)
        {
            shown = true;
        }
        else if (shown)
        {
            Chart_Removed();
            return;
        }
        // Timer callbacks can arrive less often than requested under rendering load.
        var progress = Math.Min(1.0, elapsedMilliseconds / DurationMilliseconds);
        chart.RadiusFactor = 0.1 + 0.9 * progress;
        chart.StartAngle = 360 * progress;
        if (progress >= 1.0)
        {
            Stop();
        }
    }
}
//end supportingTypes
