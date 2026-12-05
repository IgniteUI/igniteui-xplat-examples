//begin imports
import 'dart:async';
import 'dart:math' as math;
import 'package:igniteui_flutter_charts/src/igf-category-chart.dart' show IgfCategoryChartState;
import 'package:igniteui_flutter_core/src/reflection.dart' show IReflectableData;
import 'package:igniteui_flutter_core/src/type.dart' show TypeInfo, String_$type, Double_$type;
//end imports

//begin supportingTypes
class CategoryChartFrequencyItem implements IReflectableData {
    String label = '';
    double value = 0;
    // The same two columns for every reading, so one map serves them all.
    static final Map<String, TypeInfo?> _types = {
        'Label': String_$type, 'Value': Double_$type
    };
    Map<String, TypeInfo?> get propertyTypes => _types;
    Object? getValue(String? name) {
        switch (name) {
            case 'Label': return label;
            case 'Value': return value;
        }
        return null;
    }
    void setValue(String? name, Object? value) {
        switch (name) {
            case 'Label': label = value as String; break;
            case 'Value': this.value = (value as num).toDouble(); break;
        }
    }
}

class CategoryChartFrequency {
    int points = 100000;
    int refreshMilliseconds = 10;
    bool running = false;
    final math.Random _random = math.Random();
    IgfCategoryChartState? _chart;
    List<CategoryChartFrequencyItem?> _data = [];
    int _index = 0;
    Timer? _timer;

    void generate(IgfCategoryChartState target) {
        if (!identical(_chart, target)) {
            stopTimer();
            running = false;
        }
        _chart = target;
        final data = List<CategoryChartFrequencyItem?>.filled(points + 1, null, growable: true);
        var value = 100.0;
        for (var index = 0; index <= points; index++) {
            value += _random.nextDouble() * 4 - 2;
            data[index] = CategoryChartFrequencyItem()
                ..label = index.toString()
                ..value = value.roundToDouble();
        }
        _data = data;
        _index = data.length;
        target.dataSource = data;
    }

    void toggle() { running = !running; }

    // What the start/stop button reads: what it will do next, so Start while the chart is still and
    // Stop while it moves.
    String runningText() => running ? 'Stop' : 'Start';

    // The refresh interval in seconds, to the millisecond: 10 ms reads 0.010s.
    String refreshText() => '${(refreshMilliseconds / 1000).toStringAsFixed(3)}s';

    String pointsText() => toShortString(points);

    // A large count to a tenth of its thousands or millions: 100000 reads 100k, 1250000 reads 1.3m.
    String toShortString(num largeValue) {
        if (largeValue >= 1000000) {
            return '${_tenths((largeValue / 100000).round())}m';
        }
        if (largeValue >= 1000) {
            return '${_tenths((largeValue / 100).round())}k';
        }
        return largeValue.round().toString();
    }

    // Whole tenths as a number: 1000 tenths read 100 and 123 read 12.3, with no trailing .0.
    String _tenths(int tenths) {
        return tenths % 10 == 0 ? (tenths ~/ 10).toString() : (tenths / 10).toString();
    }

    void restartTimer(IgfCategoryChartState target) {
        stopTimer();
        _chart = target;
        var wasMounted = target.mounted;
        _timer = Timer.periodic(Duration(milliseconds: refreshMilliseconds), (_) {
            // View-init can run before the first Flutter frame mounts the chart.
            // Once mounted, disposing it releases the timer and its data; replacing it restarts the
            // timer against the new chart, which cancels this one.
            if (wasMounted && !target.mounted) {
                stopTimer();
                running = false;
                _chart = null;
                _data = [];
                return;
            }
            wasMounted = wasMounted || target.mounted;
            if (!running || _data.isEmpty) return;
            final arrived = CategoryChartFrequencyItem()
                ..label = (++_index).toString()
                ..value = _data.last!.value + _random.nextDouble() * 4 - 2;
            final leaving = _data.first;
            _data.add(arrived);
            target.notifyInsertItem(_data, _data.length - 1, arrived);
            _data.removeAt(0);
            target.notifyRemoveItem(_data, 0, leaving);
        });
    }

    void stop() {
        running = false;
        stopTimer();
        _chart = null;
        _data = [];
    }

    void stopTimer() {
        _timer?.cancel();
        _timer = null;
    }
}
//end supportingTypes
