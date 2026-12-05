//begin imports
import 'package:igniteui_flutter_charts/src/igf-anchored-category-series.dart' show IgfAnchoredCategorySeriesState;
import 'package:igniteui_flutter_charts/src/igf-chart-series-event-args.dart' show IgfChartSeriesEventArgsState;
import 'package:igniteui_flutter_core/src/DataTemplateMeasureInfo.dart' show DataTemplateMeasureInfo;
import 'package:igniteui_flutter_core/src/DataTemplateRenderInfo.dart' show DataTemplateRenderInfo;
import 'package:igniteui_flutter_core/src/IgfDataTemplate.dart' show IgfDataTemplate;
import 'package:igniteui_flutter_core/src/RendererBrush.dart' show RendererBrush;
import 'package:igniteui_flutter_core/src/RendererEllipseGeometry.dart' show RendererEllipseGeometry;
import 'package:igniteui_flutter_core/src/RendererFont.dart' show RendererFont;
import 'package:igniteui_flutter_core/src/RendererPath.dart' show RendererPath;
import 'package:igniteui_flutter_core/src/RendererPoint.dart' show RendererPoint;
import 'package:igniteui_flutter_core/src/RendererTextBlock.dart' show RendererTextBlock;
import 'package:igniteui_flutter_core/src/reflection.dart' show IReflectable;
//end imports

class CategoryChartMarkerTemplateSeriesAdded
{
//begin eventHandler
    void categoryChartMarkerTemplateSeriesAdded(Object? sender, IgfChartSeriesEventArgsState args) {
        // A category chart makes a series per column it is given, so there is no series in the
        // definition to hang a marker template on. The chart says when it has made one, and this is
        // where each gets its template: the value its point stands for, as a percentage, beside a
        // white dot with a dark outline -- above the dot, or below it where the change is negative,
        // pointing the same way as the column.
        //
        // The chart draws its markers itself, so the template is a render callback: measure says how
        // big the marker is, render draws it at the point's position. One template per series, so
        // the series' own valueMemberPath says which column to read.
        var series = args.series;
        if (series is! IgfAnchoredCategorySeriesState) {
            return;
        }
        var path = series.valueMemberPath;
        if (path == null || path.isEmpty) {
            return;
        }
        // Data items answer to their camel-cased member names.
        var column = path.substring(0, 1).toLowerCase() + path.substring(1);

        const double dotSize = 12;
        const double labelGap = 2;
        const double labelGapBelow = 5;
        const double fontSize = 11;

        var font = RendererFont("Verdana", fontSize, "normal", "normal");
        var black = RendererBrush.fromArgb(255, 0, 0, 0);
        var white = RendererBrush.fromArgb(255, 255, 255, 255);

        var template = IgfDataTemplate();
        template.measure = (DataTemplateMeasureInfo info) {
            info.width = dotSize;
            info.height = dotSize;
        };
        template.render = (DataTemplateRenderInfo info) {
            var renderer = info.renderer;
            if (renderer == null) {
                return;
            }
            var cx = info.xPosition;
            var cy = info.yPosition;
            var data = info.rendererData;

            // The hit test pass tells markers apart by color, so the dot is filled with the item
            // brush it is handed there, and nothing else is drawn.
            var fill = white;
            if (info.isHitTestRender) {
                var itemBrush = data?.itemBrush;
                if (itemBrush == null) {
                    return;
                }
                fill = itemBrush;
            }

            var circle = RendererEllipseGeometry();
            circle.center = RendererPoint.c1(cx, cy);
            circle.radiusX = dotSize / 2;
            circle.radiusY = dotSize / 2;
            var dot = RendererPath();
            dot.data = circle;
            dot.fill = fill;
            dot.stroke = info.isHitTestRender ? fill : black;
            dot.strokeThickness = 1;
            renderer.renderPath(dot);

            if (info.isHitTestRender) {
                return;
            }
            var item = data?.item;
            if (item is! IReflectable) {
                return;
            }
            var raw = item.getValue(column);
            if (raw is! num) {
                return;
            }
            var value = raw.toDouble();
            // Whole values print without a fraction, as the other platforms print them.
            var number = value == value.roundToDouble() ? value.toInt().toString() : value.toString();
            var text = number + "%";

            // A negative change sits below the dot and the rest above, so the label never covers
            // the column it belongs to.
            const double textHeight = fontSize * 1.25;
            renderer.setFont(font);
            var width = renderer.measureTextWidth(text);
            var label = RendererTextBlock();
            label.text = text;
            label.fill = black;
            label.canvasLeft = cx - width / 2;
            label.canvasTop = value < 0
                ? cy + dotSize / 2 + labelGapBelow
                : cy - dotSize / 2 - labelGap - textHeight;
            renderer.renderTextBlock(label);
        };
        series.markerTemplate = template;
    }
//end eventHandler
}
