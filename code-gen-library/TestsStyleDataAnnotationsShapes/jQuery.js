//begin imports
//end imports

// The chart widget's stylingShapeAnnotation event: its arguments are an object whose shapeBrush,
// shapeOutline and shapeThickness the widget reads back once the handler returns.
class TestsStyleDataAnnotationsShapes {
    //begin eventHandler
    testsStyleDataAnnotationsShapes(sender, args) {
        var o = CodeGenHelper.findByName("DataAnnotationShapeStylingOptions");
        if (o === undefined || o === null) {
            return;
        }
        // The host's options are a JsonDictionaryValue, whose value is an accessor in this product.
        var array = JSON.parse(o.value().toString());

        for (var i = 0; i < array.length; i++) {
            var item = array[i];
            var index = item.Index;
            if (index === -1) {
                this.styleShape(item, args);
                return;
            }
            if (index === args.dataIndex) {
                this.styleShape(item, args);
                return;
            }
        }
    }

    styleShape(options, args) {
        if (options.Brush !== undefined && options.Brush !== "")
            args.shapeBrush = options.Brush;
        if (options.OutlineBrush !== undefined && options.OutlineBrush !== "")
            args.shapeOutline = options.OutlineBrush;
        if (options.Thickness !== "NaN")
            args.shapeThickness = options.Thickness;
    }
    //end eventHandler
}
