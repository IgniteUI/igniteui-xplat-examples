//begin imports
import com.infragistics.mobile.controls.DataTemplateMeasureInfo
import com.infragistics.mobile.controls.DataTemplateRenderInfo
import com.infragistics.mobile.controls.IgaAnchoredCategorySeries
import com.infragistics.mobile.controls.IgaChartSeriesEventArgs
import com.infragistics.mobile.controls.IgaDataTemplate
import com.infragistics.mobile.controls.RendererBrush
import com.infragistics.mobile.controls.RendererEllipseGeometry
import com.infragistics.mobile.controls.RendererFont
import com.infragistics.mobile.controls.RendererPath
import com.infragistics.mobile.controls.RendererPoint
import com.infragistics.mobile.controls.RendererTextBlock
//end imports

public class CategoryChartMarkerTemplateSeriesAdded {

    //begin eventHandler
    public fun categoryChartMarkerTemplateSeriesAdded(sender: Any?, args: IgaChartSeriesEventArgs) {
        // A category chart makes a series per column it is given, so there is no series in the
        // definition to hang a marker template on. The chart says when it has made one, and this is
        // where each gets its template: the value its point stands for, as a percentage, beside a
        // white dot with a dark outline -- above the dot, or below it where the change is negative,
        // pointing the same way as the column.
        //
        // The chart draws its markers itself, so the template is a render callback: measure says how
        // big the marker is, render draws it at the point's position. One template per series, so
        // the series' own valueMemberPath says which column to read.
        val series = args.series as? IgaAnchoredCategorySeries ?: return

        val dotSize = 12.0
        val labelGap = 2.0
        val labelGapBelow = 5.0
        val fontSize = 11.0

        val font = RendererFont("Verdana", fontSize, "normal", "normal")
        val black = RendererBrush.fromArgb(255u, 0u, 0u, 0u)
        val white = RendererBrush.fromArgb(255u, 255u, 255u, 255u)

        val template = IgaDataTemplate()
        template.measure = { info: DataTemplateMeasureInfo ->
            info.width = dotSize
            info.height = dotSize
        }
        template.render = render@{ info: DataTemplateRenderInfo ->
            val renderer = info.renderer ?: return@render
            val cx = info.xPosition
            val cy = info.yPosition
            val data = info.rendererData

            // The hit test pass tells markers apart by color, so the dot is filled with the item
            // brush it is handed there, and nothing else is drawn.
            var fill = white
            if (info.isHitTestRender) {
                fill = data?.itemBrush ?: return@render
            }

            val dot = RendererPath()
            val circle = RendererEllipseGeometry()
            circle.center = RendererPoint(cx, cy)
            circle.radiusX = dotSize / 2
            circle.radiusY = dotSize / 2
            dot.data = circle
            dot.fill = fill
            dot.stroke = if (info.isHitTestRender) fill else black
            dot.strokeThickness = 1.0
            renderer.renderPath(dot)

            if (info.isHitTestRender) {
                return@render
            }
            val item = data?.item as? EnergyGenerationChangeItem ?: return@render
            val value = when (series.valueMemberPath?.lowercase()) {
                "solar" -> item.solar
                "coal" -> item.coal
                "hydropower" -> item.hydropower
                "wind" -> item.wind
                "nuclear" -> item.nuclear
                else -> return@render
            }
            // Whole values print without a fraction, as the other platforms print them.
            val number = if (value == Math.floor(value)) value.toLong().toString() else value.toString()
            val text = number + "%"

            // A negative change sits below the dot and the rest above, so the label never covers
            // the column it belongs to.
            val textHeight = fontSize * 1.25
            renderer.setFont(font)
            val width = renderer.measureTextWidth(text)
            val label = RendererTextBlock()
            label.text = text
            label.fill = black
            label.canvasLeft = cx - width / 2
            label.canvasTop = if (value < 0) cy + dotSize / 2 + labelGapBelow
                              else cy - dotSize / 2 - labelGap - textHeight
            renderer.renderTextBlock(label)
        }
        series.markerTemplate = template
    }
    //end eventHandler

}
