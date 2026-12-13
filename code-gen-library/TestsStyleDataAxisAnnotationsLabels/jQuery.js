//begin imports
//end imports

// The chart widget's stylingAxisAnnotation event: its arguments are an object whose labels, colors and
// border the widget reads back once the handler returns.
class TestsStyleDataAxisAnnotationsLabels {
    //begin eventHandler
    testsStyleDataAxisAnnotationsLabels(sender, args) {
        var o = CodeGenHelper.findByName("AxisAnnotationStlingOtions");
        if (o === undefined || o === null) {
            return;
        }
        // The host's options are a JsonDictionaryValue, whose value is an accessor in this product.
        var obj = JSON.parse(o.value().toString());

        for (var i = 0; i < obj.length; i++) {
            var item = obj[i];
            var index = item["Index"];
            if (index == -1) {
                this.styleShape(item, args);
                return;
            }
            if (index == args.dataIndex) {
                this.styleShape(item, args);
                return;
            }
        }
    }

    styleShape(options, args) {
        if (options.Background !== undefined && options.Background != "")
            args.background = options.Background;
        if (options.BorderColor !== undefined)
            args.borderColor = options.BorderColor;
        if (options.TextColor !== undefined)
            args.textColor = options.TextColor;
        if (options.BorderThickness != "NaN")
            args.borderThickness = options.BorderThickness;
        if (options.BorderRadius != "NaN")
            args.borderRadius = options.BorderRadius;
        if (options.XAxisLabel !== undefined && options.XAxisLabel != "")
            args.xAxisLabel = options.XAxisLabel;
        if (options.YAxisLabel !== undefined && options.YAxisLabel != "")
            args.yAxisLabel = options.YAxisLabel;
    }
    //end eventHandler
}
