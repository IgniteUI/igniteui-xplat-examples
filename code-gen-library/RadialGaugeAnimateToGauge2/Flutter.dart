//begin imports
import 'dart:ui' as ui;
import 'package:flutter/widgets.dart' as flutterWidgets;
import 'package:igniteui_flutter_core/src/IgfBrush.dart' show IgfSolidColorBrush;
import 'package:igniteui_flutter_core/src/SweepDirection.dart' show SweepDirection;
import 'package:igniteui_flutter_gauges/src/igf-radial-gauge.dart' show IgfRadialGaugeState;
import 'package:igniteui_flutter_gauges/src/igf-radial-gauge-range.dart' show IgfRadialGaugeRangeState;
import 'package:igniteui_flutter_gauges/src/RadialGaugeBackingShape.dart' show RadialGaugeBackingShape;
import 'package:igniteui_flutter_gauges/src/RadialGaugeNeedleShape.dart' show RadialGaugeNeedleShape;
import 'package:igniteui_flutter_gauges/src/RadialGaugePivotShape.dart' show RadialGaugePivotShape;
import 'package:igniteui_flutter_gauges/src/RadialGaugeScaleOversweepShape.dart' show RadialGaugeScaleOversweepShape;
import 'package:igniteui_flutter_layouts/src/igf-property-editor-property-description-button-click-event-args.dart' show IgfPropertyEditorPropertyDescriptionButtonClickEventArgsState;
//end imports

import 'package:igniteui_flutter_library/libraryManager.dart' show CodeGenHelper;

class RadialGaugeAnimateToGauge2
{
//begin eventHandler
    void radialGaugeAnimateToGauge2(Object? sender, IgfPropertyEditorPropertyDescriptionButtonClickEventArgsState args) {
        var gauge = CodeGenHelper.getDescription<IgfRadialGaugeState>("content");
        if (gauge == null) return;

        gauge.transitionDuration = 1000;
        gauge.minimumValue = 100;
        gauge.maximumValue = 200;
        gauge.value = 125;

        gauge.scaleStartAngle = 180;
        gauge.scaleEndAngle = 0;
        gauge.scaleBrush = IgfSolidColorBrush.fromString("transparent");
        gauge.scaleSweepDirection = SweepDirection.clockwise;

        gauge.backingOutline = IgfSolidColorBrush.fromString("white");
        gauge.backingBrush = IgfSolidColorBrush.fromString("white");
        gauge.backingShape = RadialGaugeBackingShape.fitted;

        gauge.needleEndExtent = 0.8;
        gauge.needleShape = RadialGaugeNeedleShape.triangle;
        gauge.needlePivotShape = RadialGaugePivotShape.circle;
        gauge.needlePivotWidthRatio = 0.1;
        gauge.needleBrush = IgfSolidColorBrush(ui.Color.fromARGB(0xFF, 0x79, 0x79, 0x7A));
        gauge.needleOutline = IgfSolidColorBrush(ui.Color.fromARGB(0xFF, 0x79, 0x79, 0x7A));

        gauge.tickBrush = IgfSolidColorBrush.fromString("transparent");
        gauge.minorTickBrush = IgfSolidColorBrush.fromString("transparent");

        gauge.labelInterval = 50;
        gauge.labelExtent = 0.935;
        // Flutter carries the whole text style rather than a size on its own.
        gauge.font = const flutterWidgets.TextStyle(fontSize: 13);

        gauge.ranges!.clear();
        gauge.ranges!.add(_radialGaugeAnimateToGauge2Range(100, 150, ui.Color.fromARGB(0xFF, 0x32, 0xF8, 0x45), 0.3, 0.9));
        gauge.ranges!.add(_radialGaugeAnimateToGauge2Range(150, 200, ui.Color.fromARGB(0xFF, 0xBF, 0x32, 0xF8), 0.3, 0.9));
    }

    IgfRadialGaugeRangeState _radialGaugeAnimateToGauge2Range(double startValue, double endValue, ui.Color color, double inner, double outer) {
        var range = IgfRadialGaugeRangeState();
        range.startValue = startValue;
        range.endValue = endValue;
        range.brush = IgfSolidColorBrush(color);
        range.outline = IgfSolidColorBrush(color);
        range.innerStartExtent = inner;
        range.innerEndExtent = inner;
        range.outerStartExtent = outer;
        range.outerEndExtent = outer;
        return range;
    }
//end eventHandler
}
