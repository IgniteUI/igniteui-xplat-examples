//begin imports
//end imports

public class CategoryChartMarkerTemplateSeriesAdded {

    //begin eventHandler
    public func categoryChartMarkerTemplateSeriesAdded(sender: Any?, args: IgsChartSeriesEventArgs?) {
        // A category chart makes a series per column it is given, so there is no series in the
        // definition to hang a marker template on. The chart says when it has made one, and this is
        // where each gets its template: the value its point stands for, as a percentage, beside a
        // white dot with a dark outline -- above the dot, or below it where the change is negative,
        // pointing the same way as the column.
        //
        // The chart draws its markers itself, so the template is a render callback: measure says how
        // big the marker is, render draws it at the point's position. One template per series, so
        // the series' own valueMemberPath says which column to read.
        guard let series = args?.series as? IgsAnchoredCategorySeries else { return }

        let dotSize = 12.0
        let labelGap = 2.0
        let labelGapBelow = 5.0
        let fontSize = 11.0

        let font = RendererFont(family: "Verdana", size: fontSize, weight: "normal", style: "normal")
        let black = RendererBrush.fromArgb(a: 255, r: 0, g: 0, b: 0)
        let white = RendererBrush.fromArgb(a: 255, r: 255, g: 255, b: 255)
        let column = series.valueMemberPath?.lowercased()

        let template = IgsDataTemplate()
        template.measure = { (info: DataTemplateMeasureInfo) in
            info.width = dotSize
            info.height = dotSize
        }
        template.render = { (info: DataTemplateRenderInfo) in
            guard let renderer = info.renderer else { return }
            let cx = info.xPosition
            let cy = info.yPosition
            let data = info.rendererData

            // The hit test pass tells markers apart by color, so the dot is filled with the item
            // brush it is handed there, and nothing else is drawn.
            var fill = white
            if info.isHitTestRender {
                guard let itemBrush = data?.itemBrush else { return }
                fill = itemBrush
            }

            let circle = RendererEllipseGeometry()
            circle.center = RendererPoint(x: cx, y: cy)
            circle.radiusX = dotSize / 2
            circle.radiusY = dotSize / 2
            let dot = RendererPath()
            dot.data = circle
            dot.fill = fill
            dot.stroke = info.isHitTestRender ? fill : black
            dot.strokeThickness = 1
            renderer.renderPath(path: dot)

            if info.isHitTestRender {
                return
            }
            guard let item = data?.item as? EnergyGenerationChangeItem else { return }
            let value: Double
            switch column {
            case "solar": value = item.solar
            case "coal": value = item.coal
            case "hydropower": value = item.hydropower
            case "wind": value = item.wind
            case "nuclear": value = item.nuclear
            default: return
            }
            // Whole values print without a fraction, as the other platforms print them.
            let number = value.rounded() == value && abs(value) < 1e15 ? String(Int64(value)) : String(value)
            let text = number + "%"

            // A negative change sits below the dot and the rest above, so the label never covers
            // the column it belongs to.
            let textHeight = fontSize * 1.25
            renderer.setFont(font: font)
            let width = renderer.measureTextWidth(text: text)
            let label = RendererTextBlock()
            label.text = text
            label.fill = black
            label.canvasLeft = cx - width / 2
            label.canvasTop = value < 0
                ? cy + dotSize / 2 + labelGapBelow
                : cy - dotSize / 2 - labelGap - textHeight
            renderer.renderTextBlock(textBlock: label)
        }
        series.markerTemplate = template
    }
    //end eventHandler

}
