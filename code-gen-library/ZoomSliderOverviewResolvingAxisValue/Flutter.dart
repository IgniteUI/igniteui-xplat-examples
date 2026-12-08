//begin imports
import 'dart:math' as math;
import 'package:igniteui_flutter_charts/src/igf-numeric-x-axis.dart' show IgfNumericXAxisState;
import 'package:igniteui_flutter_charts/src/igf-zoom-slider.dart' show IgfZoomSliderState;
import 'package:igniteui_flutter_charts/src/igf-zoom-slider-resolving-axis-value-event-args.dart' show IgfZoomSliderResolvingAxisValueEventArgsState;
import 'package:igniteui_flutter_library/libraryManager.dart' show CodeGenHelper;
//end imports

class ZoomSliderOverviewResolvingAxisValue
{
//begin eventHandler
    // The zoom slider's thumb callouts show the population at the thumb, abbreviated (e.g. 25.3M), read
    // off the main chart's logarithmic population axis.
    void zoomSliderOverviewResolvingAxisValue(IgfZoomSliderState sender, IgfZoomSliderResolvingAxisValueEventArgsState args) {
        var xAxis = CodeGenHelper.findByName<IgfNumericXAxisState>("mainXAxis")!;
        var min = xAxis.actualMinimumValue;
        var max = xAxis.actualMaximumValue;
        if (!(min > 0 && max > min)) {
            return;
        }
        var logMin = math.log(min);
        var value = math.exp(logMin + args.position * (math.log(max) - logMin));

        var suffixes = ["", "K", "M", "B", "T"];
        var suffix = 0;
        while (value >= 1000 && suffix < suffixes.length - 1) {
            value = value / 1000;
            suffix++;
        }
        // One decimal, with a trailing zero dropped, as the other platforms' rounding prints it.
        var rounded = (value * 10).round() / 10;
        var text = rounded == rounded.truncateToDouble() ? rounded.toInt().toString() : rounded.toString();
        args.value = text + suffixes[suffix];
    }
//end eventHandler
}
