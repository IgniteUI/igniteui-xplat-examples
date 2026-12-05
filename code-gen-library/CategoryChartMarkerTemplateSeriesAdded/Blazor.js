// A category chart makes a series per column it is given, so there is no series in the
// definition to hang a marker template on. The chart says when it has made one, and this is
// where each gets its template: the value its point stands for, as a percentage, beside a white
// dot with a dark outline -- above the dot, or below it where the change is negative, pointing
// the same way as the column.
//
// A marker template on the web is drawn rather than laid out: the chart asks how much room the
// marker needs, then asks it to draw into a canvas at the point's position.
igRegisterScript("CategoryChartMarkerTemplateSeriesAdded", (sender, args) => {
    if (args.series == null) {
        return;
    }
    args.series.markerTemplate = {
        measure: function (measureInfo) {
            const context = measureInfo.context;
            measureInfo.width = context.measureText("0.00").width;
            measureInfo.height = context.measureText("M").width + 12;
        },
        render: function (renderInfo) {
            const ctx = renderInfo.context;
            const x = renderInfo.xPosition;
            const y = renderInfo.yPosition;

            // The hit test pass wants the marker's area, not its appearance.
            if (renderInfo.isHitTestRender) {
                ctx.fillStyle = renderInfo.data.actualItemBrush.fill;
                ctx.fillRect(x - (renderInfo.availableWidth / 2), y - renderInfo.availableHeight,
                             renderInfo.availableWidth, renderInfo.availableHeight);
                return;
            }

            const item = renderInfo.data.item;
            if (item == null) {
                return;
            }
            // Which column this marker belongs to, so the label reads that column's value.
            const path = renderInfo.data.series.valueColumn.propertyName;
            const value = item[path];

            ctx.font = "8pt Verdana";
            ctx.textBaseline = "top";
            ctx.fillStyle = "black";
            // A negative change sits below the point, a positive one above, so the label never
            // covers the column it belongs to.
            ctx.fillText(value + "%", x - 10, value < 0 ? y + 10 : y - 20);

            ctx.strokeStyle = "black";
            ctx.fillStyle = "white";
            ctx.beginPath();
            ctx.arc(x, y, 6, 0, 2 * Math.PI);
            ctx.stroke();
            ctx.fill();
        }
    };
}, false);
