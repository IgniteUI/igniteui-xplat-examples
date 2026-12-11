//begin imports
//end imports

// The jQuery test host's scale and unscale operations, performed through the igDataChart widget's
// public API only: its scaleValue, unscaleValue and getUnscaledAngle methods and its options. A
// port of the Blazor item of the same name, which performs them on a domain chart's main chart;
// on jQuery the host takes this path for every chart.
class DomainChartScaleOp {
    //begin eventHandler
    domainChartScaleOp(container, op, name, value) {
        const element = container != null ? container.children[0] : null;
        if (element == null || !$(element).igDataChart("instance")) {
            return NaN;
        }
        const chart = $(element);
        const call = function () {
            return chart.igDataChart.apply(chart, arguments);
        };
        const axisOptions = call("option", "axes") || [];
        const seriesOptions = call("option", "series") || [];
        const findAxis = (axisName) => axisOptions.find((options) => options.name == axisName) || null;
        const findSeries = (seriesName) => seriesOptions.find((options) => options.name == seriesName) || null;

        // As the axis types the widget's axes options name scale and unscale.
        const unscaleAxis = (axis) => {
            switch (axis.type) {
                case "categoryX":
                case "categoryY":
                case "ordinalTime":
                case "ordinalTimeX":
                case "numericY":
                case "numericX":
                case "numericRadius":
                case "percentChangeY":
                    return call("unscaleValue", axis.name, value);
                case "categoryAngle":
                case "numericAngle":
                    return call("getUnscaledAngle", axis.name, value);
                case "time":
                case "timeX":
                case "categoryDateTimeX":
                    return new Date(call("unscaleValue", axis.name, value)).getTime();
            }
            return NaN;
        };

        if (op === "scale") {
            const axis = findAxis(name);
            return axis != null ? call("scaleValue", axis.name, value) : NaN;
        }
        if (op === "unscale") {
            const axis = findAxis(name);
            return axis != null ? unscaleAxis(axis) : NaN;
        }
        if (op === "unscaleRadius") {
            const series = findSeries(name);
            if (series == null || (series.type !== "bubble" && series.type !== "scatterBubble")) {
                return NaN;
            }
            const radiusScale = series.radiusScale;
            if (radiusScale == null) {
                return value;
            }
            // The scale's own defaults are Scale's: an unbounded range.
            const minimumValue = radiusScale.minimumValue !== undefined ? radiusScale.minimumValue : -Infinity;
            const maximumValue = radiusScale.maximumValue !== undefined ? radiusScale.maximumValue : Infinity;
            let minimumDataValue = Number.MAX_VALUE;
            let maximumDataValue = -Number.MAX_VALUE;
            const radiusPath = series.radiusMemberPath;
            const propertyName = radiusPath && radiusPath.charAt(0) === "[" ? radiusPath.substring(1, radiusPath.length - 1) : radiusPath;
            // A series without data of its own shows the chart's.
            const data = series.dataSource != null ? series.dataSource : call("option", "dataSource");
            for (const item of (data || [])) {
                let currRadiusValue = item != null ? item[propertyName] : null;
                if (currRadiusValue == null) {
                    currRadiusValue = NaN;
                }
                if (typeof currRadiusValue !== "number") {
                    return value;
                }
                if (isNaN(currRadiusValue)) {
                    continue;
                }
                minimumDataValue = Math.min(minimumDataValue, currRadiusValue);
                maximumDataValue = Math.max(maximumDataValue, currRadiusValue);
            }
            const p = (value - minimumValue) / (maximumValue - minimumValue);
            return minimumDataValue + p * (maximumDataValue - minimumDataValue);
        }
        return NaN;
    }
    //end eventHandler
}
