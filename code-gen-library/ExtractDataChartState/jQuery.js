//begin imports
//end imports

// The jQuery test host's DataChart state, read through the igDataChart widget's public API only: its
// options and its methods. The values are those the host's ChartStateHelper.GetAxisState,
// GetSeriesState and GetFragmentState read from a chart's axes and series on the other platforms,
// gathered here for the host to put into its ChartStateData, which serializes them as it does
// everywhere else. Sibling of the Blazor item of the same name, which reads them from the chart
// element.
class ExtractDataChartState {
    //begin eventHandler
    extractDataChartState(container) {
        // The types the widget's axes and series options name (dvCommonWidget's
        // _createAxisFromTypeHelper and _createSeriesFromTypeHelper), each with the type it creates
        // and the classifications the state helpers branch on, as that type reports them.
        const seriesTypes = {
            "area": ["AreaSeries", "isCategory"],
            "bar": ["BarSeries", "isCategory", "isVertical"],
            "column": ["ColumnSeries", "isCategory"],
            "line": ["LineSeries", "isCategory"],
            "rangeArea": ["RangeAreaSeries", "isCategory", "isRange"],
            "rangeColumn": ["RangeColumnSeries", "isCategory", "isRange"],
            "rangeBar": ["RangeBarSeries", "isCategory", "isRange", "isVertical"],
            "splineArea": ["SplineAreaSeries", "isCategory"],
            "spline": ["SplineSeries", "isCategory"],
            "stepArea": ["StepAreaSeries", "isCategory"],
            "stepLine": ["StepLineSeries", "isCategory"],
            "waterfall": ["WaterfallSeries", "isCategory"],
            "verticalArea": ["VerticalAreaSeries", "isCategory", "isVertical"],
            "verticalLine": ["VerticalLineSeries", "isCategory", "isVertical"],
            "verticalPoint": ["VerticalPointSeries", "isCategory", "isVertical"],
            "verticalSpline": ["VerticalSplineSeries", "isCategory", "isVertical"],
            "verticalSplineArea": ["VerticalSplineAreaSeries", "isCategory", "isVertical"],
            "verticalStepArea": ["VerticalStepAreaSeries", "isCategory", "isVertical"],
            "verticalStepLine": ["VerticalStepLineSeries", "isCategory", "isVertical"],
            "verticalWaterfall": ["VerticalWaterfallSeries", "isCategory", "isVertical"],
            "sankey": ["SankeySeries"],
            "radialSankey": ["RadialSankeySeries"],
            "financial": ["FinancialPriceSeries", "isFinancial"],
            "typicalPriceIndicator": ["TypicalPriceIndicator", "isFinancial"],
            "polarArea": ["PolarAreaSeries", "isPolar"],
            "polarLine": ["PolarLineSeries", "isPolar"],
            "polarSpline": ["PolarSplineSeries", "isPolar"],
            "polarSplineArea": ["PolarSplineAreaSeries", "isPolar"],
            "polarScatter": ["PolarScatterSeries", "isPolar"],
            "radialColumn": ["RadialColumnSeries", "isRadial"],
            "radialLine": ["RadialLineSeries", "isRadial"],
            "radialPie": ["RadialPieSeries", "isRadial"],
            "radialArea": ["RadialAreaSeries", "isRadial"],
            "scatterPoint": ["ScatterSeries", "isScatter"],
            "scatter": ["ScatterSeries", "isScatter"],
            "scatterHD": ["HighDensityScatterSeries", "isScatter"],
            "highDensityScatter": ["HighDensityScatterSeries", "isScatter"],
            "scatterLine": ["ScatterLineSeries", "isScatter"],
            "scatterSpline": ["ScatterSplineSeries", "isScatter"],
            "scatterBubble": ["BubbleSeries", "isScatter"],
            "bubble": ["BubbleSeries", "isScatter"],
            "scatterArea": ["ScatterAreaSeries"],
            "scatterContour": ["ScatterContourSeries"],
            "scatterPolyline": ["ScatterPolylineSeries"],
            "scatterPolygon": ["ScatterPolygonSeries"],
            "absoluteVolumeOscillatorIndicator": ["AbsoluteVolumeOscillatorIndicator", "isFinancial"],
            "averageTrueRangeIndicator": ["AverageTrueRangeIndicator", "isFinancial"],
            "accumulationDistributionIndicator": ["AccumulationDistributionIndicator", "isFinancial"],
            "averageDirectionalIndexIndicator": ["AverageDirectionalIndexIndicator", "isFinancial"],
            "geographicShape": ["GeographicShapeSeries"],
            "geographicSymbol": ["GeographicSymbolSeries"],
            "geographicScatterArea": ["GeographicScatterAreaSeries"],
            "geographicContourLine": ["GeographicContourLineSeries"],
            "geographicHighDensityScatter": ["GeographicHighDensityScatterSeries"],
            "geographicProportionalSymbol": ["GeographicProportionalSymbolSeries"],
            "geographicTileSeries": ["GeographicTileSeries"],
            "geographicPolyline": ["GeographicPolylineSeries"],
            "bollingerBandWidthIndicator": ["BollingerBandWidthIndicator", "isFinancial"],
            "chaikinOscillatorIndicator": ["ChaikinOscillatorIndicator", "isFinancial"],
            "chaikinVolatilityIndicator": ["ChaikinVolatilityIndicator", "isFinancial"],
            "commodityChannelIndexIndicator": ["CommodityChannelIndexIndicator", "isFinancial"],
            "detrendedPriceOscillatorIndicator": ["DetrendedPriceOscillatorIndicator", "isFinancial"],
            "easeOfMovementIndicator": ["EaseOfMovementIndicator", "isFinancial"],
            "fastStochasticOscillatorIndicator": ["FastStochasticOscillatorIndicator", "isFinancial"],
            "forceIndexIndicator": ["ForceIndexIndicator", "isFinancial"],
            "fullStochasticOscillatorIndicator": ["FullStochasticOscillatorIndicator", "isFinancial"],
            "marketFacilitationIndexIndicator": ["MarketFacilitationIndexIndicator", "isFinancial"],
            "massIndexIndicator": ["MassIndexIndicator", "isFinancial"],
            "medianPriceIndicator": ["MedianPriceIndicator", "isFinancial"],
            "moneyFlowIndexIndicator": ["MoneyFlowIndexIndicator", "isFinancial"],
            "movingAverageConvergenceDivergenceIndicator": ["MovingAverageConvergenceDivergenceIndicator", "isFinancial"],
            "negativeVolumeIndexIndicator": ["NegativeVolumeIndexIndicator", "isFinancial"],
            "onBalanceVolumeIndicator": ["OnBalanceVolumeIndicator", "isFinancial"],
            "percentagePriceOscillatorIndicator": ["PercentagePriceOscillatorIndicator", "isFinancial"],
            "percentageVolumeOscillatorIndicator": ["PercentageVolumeOscillatorIndicator", "isFinancial"],
            "positiveVolumeIndexIndicator": ["PositiveVolumeIndexIndicator", "isFinancial"],
            "priceVolumeTrendIndicator": ["PriceVolumeTrendIndicator", "isFinancial"],
            "rateOfChangeAndMomentumIndicator": ["RateOfChangeAndMomentumIndicator", "isFinancial"],
            "relativeStrengthIndexIndicator": ["RelativeStrengthIndexIndicator", "isFinancial"],
            "slowStochasticOscillatorIndicator": ["SlowStochasticOscillatorIndicator", "isFinancial"],
            "standardDeviationIndicator": ["StandardDeviationIndicator", "isFinancial"],
            "stochRSIIndicator": ["StochRSIIndicator", "isFinancial"],
            "trixIndicator": ["TRIXIndicator", "isFinancial"],
            "ultimateOscillatorIndicator": ["UltimateOscillatorIndicator", "isFinancial"],
            "weightedCloseIndicator": ["WeightedCloseIndicator", "isFinancial"],
            "williamsPercentRIndicator": ["WilliamsPercentRIndicator", "isFinancial"],
            "bollingerBandsOverlay": ["BollingerBandsOverlay", "isFinancial"],
            "priceChannelOverlay": ["PriceChannelOverlay", "isFinancial"],
            "customIndicator": ["CustomIndicator", "isFinancial"],
            "point": ["PointSeries", "isCategory"],
            "stackedColumn": ["StackedColumnSeries", "isCategory", "isStacked"],
            "stacked100Column": ["Stacked100ColumnSeries", "isCategory", "isStacked"],
            "stackedArea": ["StackedAreaSeries", "isCategory", "isStacked"],
            "stacked100Area": ["Stacked100AreaSeries", "isCategory", "isStacked"],
            "stackedBar": ["StackedBarSeries", "isCategory", "isStacked", "isVertical"],
            "stacked100Bar": ["Stacked100BarSeries", "isCategory", "isStacked", "isVertical"],
            "stackedLine": ["StackedLineSeries", "isCategory", "isStacked"],
            "stacked100Line": ["Stacked100LineSeries", "isCategory", "isStacked"],
            "stackedSpline": ["StackedSplineSeries", "isCategory", "isStacked"],
            "stacked100Spline": ["Stacked100SplineSeries", "isCategory", "isStacked"],
            "stackedSplineArea": ["StackedSplineAreaSeries", "isCategory", "isStacked"],
            "stacked100SplineArea": ["Stacked100SplineAreaSeries", "isCategory", "isStacked"],
            "stackedFragment": ["StackedFragmentSeries"],
            "crosshairLayer": ["CrosshairLayer", "isAnnotationLayer"],
            "finalValueLayer": ["FinalValueLayer", "isAnnotationLayer"],
            "trendLineLayer": ["TrendLineLayer", "isAnnotationLayer"],
            "valueLayer": ["ValueLayer", "isAnnotationLayer"],
            "userAnnotationLayer": ["UserAnnotationLayer", "isAnnotationLayer"],
            "userAnnotationToolTipLayer": ["UserAnnotationToolTipLayer", "isAnnotationLayer"],
            "calloutLayer": ["CalloutLayer", "isAnnotationLayer"],
            "categoryHighlightLayer": ["CategoryHighlightLayer", "isAnnotationLayer"],
            "categoryItemHighlightLayer": ["CategoryItemHighlightLayer", "isAnnotationLayer"],
            "itemToolTipLayer": ["ItemToolTipLayer", "isAnnotationLayer"],
            "categoryToolTipLayer": ["CategoryToolTipLayer", "isAnnotationLayer"],
            "valueOverlay": ["ValueOverlay"],
            "dataToolTipLayer": ["DataToolTipLayer", "isAnnotationLayer"],
            "dataAnnotationBandLayer": ["DataAnnotationBandLayer", "isAnnotationLayer"],
            "dataAnnotationLineLayer": ["DataAnnotationLineLayer", "isAnnotationLayer"],
            "dataAnnotationRectLayer": ["DataAnnotationRectLayer", "isAnnotationLayer"],
            "dataAnnotationSliceLayer": ["DataAnnotationSliceLayer", "isAnnotationLayer"],
            "dataAnnotationStripLayer": ["DataAnnotationStripLayer", "isAnnotationLayer"]
        };
        const axisTypes = {
            "numericX": ["NumericXAxis", "isNumeric"],
            "numericY": ["NumericYAxis", "isNumeric"],
            "categoryX": ["CategoryXAxis", "isCategory"],
            "categoryDateTimeX": ["CategoryDateTimeXAxis", "isCategory", "isDateTime"],
            "categoryY": ["CategoryYAxis", "isCategory"],
            "categoryAngle": ["CategoryAngleAxis", "isCategory"],
            "proportionalCategoryAngle": ["ProportionalCategoryAngleAxis", "isCategory"],
            "numericAngle": ["NumericAngleAxis", "isNumeric"],
            "numericRadius": ["NumericRadiusAxis", "isNumeric"],
            "time": ["TimeXAxis", "isCategory", "isDateTime"],
            "timeX": ["TimeXAxis", "isCategory", "isDateTime"],
            "percentChangeY": ["PercentChangeYAxis", "isNumeric"],
            "ordinalTime": ["OrdinalTimeXAxis", "isCategory"],
            "ordinalTimeX": ["OrdinalTimeXAxis", "isCategory"]
        };

        const result = { axes: [], series: [] };
        const element = container != null ? container.children[0] : null;
        if (element == null || !$(element).igDataChart("instance")) {
            return result;
        }
        const chart = $(element);
        const call = function () {
            return chart.igDataChart.apply(chart, arguments);
        };
        // An option the chart was not given has the property's default, which is what the
        // state helpers read from the chart's axes and series.
        const optionOr = (options, key, fallback) => options[key] === undefined || options[key] === null ? fallback : options[key];
        const has = (entry, flag) => entry != null && entry.indexOf(flag) > 0;

        const axisOptions = call("option", "axes") || [];
        const seriesOptions = call("option", "series") || [];
        const chartData = call("option", "dataSource");
        // Axes and series refer to one another by name; a name the chart has no such part for
        // refers to none.
        const axisNames = {};
        for (const options of axisOptions) {
            if (options.name != null) {
                axisNames[options.name] = true;
            }
        }
        const seriesNames = {};
        for (const options of seriesOptions) {
            if (options.name != null) {
                seriesNames[options.name] = true;
            }
        }
        const axisName = (name) => name != null && axisNames[name] ? name : null;
        // A part without data of its own shows the chart's.
        const dataOf = (options) => optionOr(options, "dataSource", chartData == null ? null : chartData);

        // ChartStateHelper.GetAxisState.
        for (const options of axisOptions) {
            const entry = axisTypes[options.type];
            const type = entry ? entry[0] : options.type;
            const name = options.name;
            const axis = {
                name: name,
                type: type,
                isInverted: optionOr(options, "isInverted", false),
                labelFormat: optionOr(options, "labelFormat", null),
                interval: NaN,
                minorInterval: NaN
            };
            if (has(entry, "isNumeric")) {
                axis.referenceValue = optionOr(options, "referenceValue", 0);
                axis.isLogarithmic = optionOr(options, "isLogarithmic", false);
                axis.logarithmBase = optionOr(options, "logarithmBase", 10);
                axis.interval = call("getActualInterval", name);
                axis.minorInterval = call("getActualMinorInterval", name);
                axis.minimumValue = call("getActualMinimumValue", name);
                axis.maximumValue = call("getActualMaximumValue", name);
            }
            if (has(entry, "isCategory")) {
                if (options.label != null) {
                    axis.label = options.label;
                }
                const data = dataOf(options);
                if (data != null) {
                    axis.datasource = data;
                }
                axis.minimumValue = 0;
                axis.maximumValue = data != null && data.length !== undefined ? data.length : 0;
            }
            if (has(entry, "isDateTime")) {
                axis.datetimepath = optionOr(options, "dateTimeMemberPath", null);
                axis.minimumValue = +call("getActualMinimumValue", name);
                axis.maximumValue = +call("getActualMaximumValue", name);
                if (type !== "TimeXAxis") {
                    axis.interval = call("getActualInterval", name);
                }
            }
            result.axes.push(axis);
        }

        // ChartStateHelper.GetSeriesState.
        const seriesState = (options) => {
            const entry = seriesTypes[options.type];
            const type = entry ? entry[0] : options.type;
            const name = options.name;
            const series = {
                name: name,
                type: type,
                actualAreaFillOpacity: call("getSeriesActualAreaFillOpacity", name),
                actualMarkerFillOpacity: call("getSeriesActualMarkerFillOpacity", name),
                actualHighlightingFadeOpacity: call("getSeriesActualHighlightingFadeOpacity", name)
            };
            const data = dataOf(options);
            if (data != null) {
                series.datasource = data;
            }
            if (options.highlightedDataSource != null) {
                series.highlightDatasource = options.highlightedDataSource;
            }
            const categoryGeometry = () => {
                series.categoryWidth = call("getSeriesCategoryWidth", name);
                series.offset = call("getSeriesOffsetValue", name);
            };
            const xyAxes = () => {
                const x = axisName(options.xAxis);
                const y = axisName(options.yAxis);
                if (x != null) {
                    series.xAxis = x;
                }
                if (y != null) {
                    series.yAxis = y;
                }
            };
            if (has(entry, "isCategory") && !has(entry, "isRange") && !has(entry, "isStacked")) {
                series.valuePath = optionOr(options, "valueMemberPath", null);
                series.highlightedValuePath = optionOr(options, "highlightedValueMemberPath", null);
                if (has(entry, "isVertical")) {
                    series.isBar = true;
                }
                xyAxes();
                if (series.yAxis != null && series.xAxis != null) {
                    categoryGeometry();
                }
            } else if (has(entry, "isRange")) {
                series.highPath = optionOr(options, "highMemberPath", null);
                series.lowPath = optionOr(options, "lowMemberPath", null);
                if (has(entry, "isVertical")) {
                    series.isBar = true;
                }
                xyAxes();
                if (series.yAxis != null && series.xAxis != null) {
                    categoryGeometry();
                }
            } else if (has(entry, "isFinancial")) {
                series.openPath = optionOr(options, "openMemberPath", null);
                series.closePath = optionOr(options, "closeMemberPath", null);
                series.lowPath = optionOr(options, "lowMemberPath", null);
                series.highPath = optionOr(options, "highMemberPath", null);
                xyAxes();
                if (series.yAxis != null && series.xAxis != null) {
                    categoryGeometry();
                }
            } else if (has(entry, "isScatter")) {
                xyAxes();
                if (type === "BubbleSeries" && options.radiusScale != null) {
                    // The scale's own defaults are Scale's: an unbounded range.
                    series.radiusScale = {
                        minimumValue: optionOr(options.radiusScale, "minimumValue", -Infinity),
                        maximumValue: optionOr(options.radiusScale, "maximumValue", Infinity),
                        isLogarithmic: optionOr(options.radiusScale, "isLogarithmic", false)
                    };
                }
            } else if (has(entry, "isStacked") && !has(entry, "isVertical")) {
                xyAxes();
                if (series.xAxis != null && series.yAxis != null) {
                    categoryGeometry();
                }
            } else if (has(entry, "isStacked") && has(entry, "isVertical")) {
                series.isBar = true;
                xyAxes();
                categoryGeometry();
            } else if (has(entry, "isRadial")) {
                const angle = axisName(options.angleAxis);
                const value = axisName(options.valueAxis);
                if (angle != null) {
                    series.xAxis = angle;
                }
                if (value != null) {
                    series.yAxis = value;
                }
                series.valuePath = optionOr(options, "valueMemberPath", null);
                series.highlightedValuePath = optionOr(options, "highlightedValueMemberPath", null);
                if (series.xAxis != null && series.yAxis != null) {
                    categoryGeometry();
                }
            } else if (has(entry, "isPolar")) {
                const angle = axisName(options.angleAxis);
                const radius = axisName(options.radiusAxis);
                if (angle != null) {
                    series.xAxis = angle;
                }
                if (radius != null) {
                    series.yAxis = radius;
                }
            } else if (has(entry, "isAnnotationLayer") &&
                (type === "CrosshairLayer" || type === "FinalValueLayer" || type === "CalloutLayer")) {
                series.targetSeriesName = options.targetSeries != null && seriesNames[options.targetSeries] ? options.targetSeries : "";
            }
            return series;
        };

        // ChartStateHelper.GetFragmentState.
        const fragmentState = (options) => {
            const entry = seriesTypes[options.type];
            return {
                name: options.name,
                type: entry ? entry[0] : options.type,
                valuePath: optionOr(options, "valueMemberPath", null),
                actualAreaFillOpacity: call("getSeriesActualAreaFillOpacity", options.name),
                actualMarkerFillOpacity: call("getSeriesActualMarkerFillOpacity", options.name),
                actualHighlightingFadeOpacity: call("getSeriesActualHighlightingFadeOpacity", options.name)
            };
        };

        let index = 0;
        for (const options of seriesOptions) {
            const series = seriesState(options);
            series.index = index++;
            result.series.push(series);
            if (has(seriesTypes[options.type], "isStacked")) {
                let fragmentIndex = 0;
                for (const fragmentOptions of (options.series || [])) {
                    const fragment = fragmentState(fragmentOptions);
                    fragment.index = fragmentIndex++;
                    fragment.categoryWidth = series.categoryWidth;
                    fragment.offset = series.offset;
                    fragment.xAxis = series.xAxis;
                    fragment.yAxis = series.yAxis;
                    result.series.push(fragment);
                }
            }
        }
        return result;
    }
    //end eventHandler
}
