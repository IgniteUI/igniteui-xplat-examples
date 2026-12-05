//begin imports
import Foundation;
//end imports

public class DoughnutChartSelectionOnViewInit {
    //begin eventHandler
    //Swift: Action
    public func doughnutChartSelectionOnViewInit() {
        let series = CodeGenHelper.findByName(IgsRingSeries.self, "ringSeries")!;
        // The readout is the selected slice's category over its share -- "Cooling" and "37%" -- or
        // "No Selection" and "0%" when nothing is selected.
        var item: EnergyGlobalDemandItem? = nil;
        if let data = series.dataSource, data.count > 0 {
            item = data[0] as? EnergyGlobalDemandItem;
        }
        CodeGenHelper.findByName(IgsPropertyEditorPropertyDescription.self, "SelectedSlice")!.primitiveValue = item == nil ? "No Selection" : (item!.category ?? "");
        CodeGenHelper.findByName(IgsPropertyEditorPropertyDescription.self, "SelectedSliceValue")!.primitiveValue = item == nil ? "0%" : String(format: "%.0f", item!.value) + "%";
    }
    //end eventHandler
}
