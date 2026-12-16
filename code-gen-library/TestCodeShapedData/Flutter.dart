//begin data
import 'dart:collection' show ListBase;
import 'package:igniteui_flutter_core/src/reflection.dart' show IReflectableData;
import 'package:igniteui_flutter_core/src/type.dart' show Double_$type, String_$type, TypeInfo;

// The keys stay as the C# and TypeScript spell them. A data item defined in
// code keeps its own casing across platforms -- only the items generated from
// XPLAT.json are camelized -- and these are the names the member paths in the
// descriptions ask for. The Dart fields are camelCase, as Dart wants them.
class TestCodeShapedDataItem implements IReflectableData {
    String? name = null;
    double value = 0;


    static final Map<String, TypeInfo?> _propertyTypes = {
        "Name": String_$type,
        "Value": Double_$type,
    };
    Map<String, TypeInfo?> get propertyTypes => _propertyTypes;

    Object? getValue(String? propertyName) {
        switch (propertyName) {
            case "Name":
                return this.name;
            case "Value":
                return this.value;
        }
        return null;
    }

    void setValue(String? propertyName, Object? value) {
        switch (propertyName) {
            case "Name":
                this.name = value as String?;
                break;
            case "Value":
                this.value = (value as num).toDouble();
                break;
        }
    }
}

class TestCodeShapedData extends ListBase<TestCodeShapedDataItem?> {
    final List<TestCodeShapedDataItem?> _items = <TestCodeShapedDataItem?>[];

    @override
    int get length => _items.length;

    @override
    set length(int value) => _items.length = value;

    @override
    TestCodeShapedDataItem? operator [](int index) => _items[index];

    @override
    void operator []=(int index, TestCodeShapedDataItem? value) => _items[index] = value;

    @override
    void add(TestCodeShapedDataItem? element) => _items.add(element);

    TestCodeShapedData() {
        this.add((TestCodeShapedDataItem()
            ..name = "first"
            ..value = 1
        ));
        this.add((TestCodeShapedDataItem()
            ..name = "second"
            ..value = 2
        ));
    }
}
//end data
