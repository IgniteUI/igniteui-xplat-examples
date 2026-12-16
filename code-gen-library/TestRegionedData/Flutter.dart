//begin data
import 'dart:collection' show ListBase;
import 'package:igniteui_flutter_core/src/reflection.dart' show IReflectableData;
import 'package:igniteui_flutter_core/src/type.dart' show String_$type, TypeInfo;

// The keys stay as the C# and TypeScript spell them -- see TestCodeShapedData.
class TestRegionedDataItem implements IReflectableData {
    String? name = null;


    static final Map<String, TypeInfo?> _propertyTypes = {
        "Name": String_$type,
    };
    Map<String, TypeInfo?> get propertyTypes => _propertyTypes;

    Object? getValue(String? propertyName) {
        switch (propertyName) {
            case "Name":
                return this.name;
        }
        return null;
    }

    void setValue(String? propertyName, Object? value) {
        switch (propertyName) {
            case "Name":
                this.name = value as String?;
                break;
        }
    }
}

//begin TestRegionedLookup
class TestRegionedLookup {
    static List<String> names() {
        return <String>["first", "second"];
    }
}
//end TestRegionedLookup
//begin TestRegionedRows
class TestRegionedData extends ListBase<TestRegionedDataItem?> {
    final List<TestRegionedDataItem?> _items = <TestRegionedDataItem?>[];

    @override
    int get length => _items.length;

    @override
    set length(int value) => _items.length = value;

    @override
    TestRegionedDataItem? operator [](int index) => _items[index];

    @override
    void operator []=(int index, TestRegionedDataItem? value) => _items[index] = value;

    @override
    void add(TestRegionedDataItem? element) => _items.add(element);

    TestRegionedData() {
        for (var name in TestRegionedLookup.names()) {
            this.add((TestRegionedDataItem()..name = name));
        }
    }
}
//end TestRegionedRows
//end data
