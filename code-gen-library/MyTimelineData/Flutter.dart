//begin data
import 'dart:collection' show ListBase;
import 'package:igniteui_flutter_core/src/reflection.dart' show IReflectableData;
import 'package:igniteui_flutter_core/src/type.dart' show Date_$type, Double_$type, Int_$type, String_$type, TypeInfo;

// The keys stay as the C# and TypeScript spell them: a data item defined in
// code keeps its own casing across platforms, and these are the names the
// member paths in the descriptions ask for.
class MyTimelineInfo implements IReflectableData {
    int index = 0;
    double value = 0;
    String? label = null;
    String? details = null;
    // Kotlin parses this with SimpleDateFormat("yyyy-MM-dd"), which reads a bare
    // date in the local zone; DateTime.parse does the same for an ISO date with
    // no zone on it.
    DateTime? date = null;


    static final Map<String, TypeInfo?> _propertyTypes = {
        "Index": Int_$type,
        "Value": Double_$type,
        "Label": String_$type,
        "Details": String_$type,
        "Date": Date_$type,
    };
    Map<String, TypeInfo?> get propertyTypes => _propertyTypes;

    Object? getValue(String? propertyName) {
        switch (propertyName) {
            case "Index":
                return this.index;
            case "Value":
                return this.value;
            case "Label":
                return this.label;
            case "Details":
                return this.details;
            case "Date":
                return this.date;
        }
        return null;
    }

    void setValue(String? propertyName, Object? value) {
        switch (propertyName) {
            case "Index":
                this.index = (value as num).toInt();
                break;
            case "Value":
                this.value = (value as num).toDouble();
                break;
            case "Label":
                this.label = value as String?;
                break;
            case "Details":
                this.details = value as String?;
                break;
            case "Date":
                this.date = value as DateTime?;
                break;
        }
    }
}

class MyTimelineData extends ListBase<MyTimelineInfo?> {
    final List<MyTimelineInfo?> _items = <MyTimelineInfo?>[];

    @override
    int get length => _items.length;

    @override
    set length(int value) => _items.length = value;

    @override
    MyTimelineInfo? operator [](int index) => _items[index];

    @override
    void operator []=(int index, MyTimelineInfo? value) => _items[index] = value;

    @override
    void add(MyTimelineInfo? element) => _items.add(element);

    MyTimelineData() {
        this.add(MyTimelineInfo()..index = 0..label = "0"..value = 10.0..date = DateTime.parse("2000-01-11"));
        this.add(MyTimelineInfo()..index = 1..label = "1"..value = 40.0..date = DateTime.parse("2000-01-12"));
        this.add(MyTimelineInfo()..index = 2..label = "2"..value = 20.0..date = DateTime.parse("2000-01-13"));
        this.add(MyTimelineInfo()..index = 3..label = "3"..value = 30.0..date = DateTime.parse("2000-01-14"));
    }
}
//end data
