//begin imports
using Infragistics.Controls.Description;
using Infragistics.Controls.Layouts;
using Infragistics.Controls.Charts;
//end imports

public class EditorChangeStackedSeriesType
{
    //begin eventHandler
    // Every stacked type carries the same five fragments, one per fuel, so they are built once and
    // handed to whichever stack the reader picks.
    private StackedFragmentSeries[] Fragments()
    {
        var fuels = new string[] { "Coal", "Hydro", "Nuclear", "Gas", "Oil" };
        var made = new StackedFragmentSeries[fuels.Length];
        for (var i = 0; i < fuels.Length; i++)
        {
            var fragment = new StackedFragmentSeries();
            fragment.ValueMemberPath = fuels[i];
            fragment.Title = fuels[i];
            made[i] = fragment;
        }
        return made;
    }

    private StackedSeriesBase Make(string name)
    {
        switch (name)
        {
            case "Stacked Area Series": return new StackedAreaSeries();
            case "Stacked 100 Area Series": return new Stacked100AreaSeries();
            case "Stacked Bar Series": return new StackedBarSeries();
            case "Stacked 100 Bar Series": return new Stacked100BarSeries();
            case "Stacked 100 Column Series": return new Stacked100ColumnSeries();
            case "Stacked Line Series": return new StackedLineSeries();
            case "Stacked 100 Line Series": return new Stacked100LineSeries();
            case "Stacked Spline Series": return new StackedSplineSeries();
            case "Stacked 100 Spline Series": return new Stacked100SplineSeries();
        }
        return new StackedColumnSeries();
    }

    //WPF: Infragistics.Controls.Layouts.PropertyEditorPropertyDescriptionChangedEventHandler
    public void EditorChangeStackedSeriesType(object sender, PropertyEditorPropertyDescriptionChangedEventArgs args)
    {
        var chart = CodeGenHelper.GetDescription<XamDataChart>("content");
        var name = args.NewValue.ToString();

        // A bar stack grows along the other axis, so it reads the category down the side and the
        // numbers across the bottom; every other type is the other way round. Both pairs of axes
        // are declared, and the swap is which pair is on the chart and given to this stack: the
        // other pair is taken off, so the chart shows only the axes the stack is plotted against.
        var bar = name.IndexOf("Bar") >= 0;
        var stack = Make(name);
        stack.ItemsSource = chart.Series[0].ItemsSource;
        // Which axis is the category one separates the two stacked bases, so each is reached through
        // the base that declares the pair it has rather than through the one they share.
        chart.Series.Clear();
        chart.Axes.Clear();
        if (bar)
        {
            var numXAxis = CodeGenHelper.FindByName<NumericXAxis>("numXAxis");
            var catYAxis = CodeGenHelper.FindByName<CategoryYAxis>("catYAxis");
            chart.Axes.Add(numXAxis);
            chart.Axes.Add(catYAxis);
            var vertical = (VerticalStackedSeriesBase)stack;
            vertical.XAxis = numXAxis;
            vertical.YAxis = catYAxis;
        }
        else
        {
            var catXAxis = CodeGenHelper.FindByName<CategoryXAxis>("catXAxis");
            var numYAxis = CodeGenHelper.FindByName<NumericYAxis>("numYAxis");
            chart.Axes.Add(catXAxis);
            chart.Axes.Add(numYAxis);
            var horizontal = (HorizontalStackedSeriesBase)stack;
            horizontal.XAxis = catXAxis;
            horizontal.YAxis = numYAxis;
        }

        foreach (var fragment in Fragments())
        {
            stack.Series.Add(fragment);
        }

        chart.Series.Add(stack);
    }
    //end eventHandler
}
