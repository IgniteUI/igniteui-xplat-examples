//begin imports
using Infragistics.Controls.Charts;
using Infragistics.Portable.Components.Data;
using System;
//end imports

public class CategoryChartMarkerTemplateSeriesAdded
{
    //begin eventHandler
    //WinUI: Infragistics.Controls.Charts.ChartSeriesEventHandler
    public void CategoryChartMarkerTemplateSeriesAdded(object sender, ChartSeriesEventArgs args)
    {
        // A category chart makes a series per column it is given, so there is no series in the
        // definition to hang a marker template on. The chart says when it has made one, and this is
        // where each gets its template: the value its point stands for, as a percentage, beside a
        // white dot with a dark outline -- above the dot, or below it where the change is negative,
        // pointing the same way as the column.
        //
        // This chart draws its markers itself, so the template is a render callback rather than
        // markup: Measure says how big the marker is, Render draws it at the point's position. One
        // template per series, so the series' own ValueMemberPath says which column to read.
        var series = args.Series as AnchoredCategorySeries;
        if (series == null)
        {
            return;
        }

        const double DotSize = 12;
        const double LabelGap = 2;
        const double LabelGapBelow = 5;
        const double FontSize = 11;

        var font = new RendererFont("Verdana", FontSize, "normal", "normal");
        var black = RendererBrush.FromArgb(255, 0, 0, 0);
        var white = RendererBrush.FromArgb(255, 255, 255, 255);

        series.MarkerTemplate = new Infragistics.Portable.Components.Data.DataTemplate
        {
            Measure = info =>
            {
                info.Width = DotSize;
                info.Height = DotSize;
            },
            Render = info =>
            {
                var renderer = info.Renderer;
                if (renderer == null)
                {
                    return;
                }

                double cx = info.XPosition;
                double cy = info.YPosition;
                var data = info.RendererData;

                // The hit test pass tells markers apart by color, so the dot is filled with the item
                // brush it is handed there, and nothing else is drawn.
                var fill = white;
                if (info.IsHitTestRender)
                {
                    if (data == null || data.ItemBrush == null)
                    {
                        return;
                    }
                    fill = data.ItemBrush;
                }

                renderer.RenderPath(new RendererPath
                {
                    Data = new RendererEllipseGeometry
                    {
                        Center = new RendererPoint(cx, cy),
                        RadiusX = DotSize / 2,
                        RadiusY = DotSize / 2,
                    },
                    Fill = fill,
                    Stroke = info.IsHitTestRender ? fill : black,
                    StrokeThickness = 1,
                });

                if (info.IsHitTestRender || data == null || data.Item == null ||
                    string.IsNullOrEmpty(series.ValueMemberPath))
                {
                    return;
                }
                var property = data.Item.GetType().GetProperty(series.ValueMemberPath);
                if (property == null)
                {
                    return;
                }
                var value = Convert.ToDouble(property.GetValue(data.Item, null));
                var text = value + "%";

                // A negative change sits below the dot and the rest above, so the label never covers
                // the column it belongs to.
                double textHeight = FontSize * 1.25;
                renderer.SetFont(font);
                double width = renderer.MeasureTextWidth(text);
                renderer.RenderTextBlock(new RendererTextBlock
                {
                    Text = text,
                    Fill = black,
                    CanvasLeft = cx - width / 2,
                    CanvasTop = value < 0
                        ? cy + DotSize / 2 + LabelGapBelow
                        : cy - DotSize / 2 - LabelGap - textHeight,
                });
            },
        };
    }
    //end eventHandler
}
