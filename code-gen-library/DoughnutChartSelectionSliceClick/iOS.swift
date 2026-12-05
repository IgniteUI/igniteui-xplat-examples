//begin imports
import Foundation;
//end imports

public class DoughnutChartSelectionSliceClick {
    //begin eventHandler
    public func doughnutChartSelectionSliceClick(sender: Any?, args: IgsSliceClickEventArgs?) {
        let series = CodeGenHelper.findByName(IgsRingSeries.self, "ringSeries")!;
        let index = args!.isSelected ? args!.index : -1;
        // The readout is the selected slice's category over its share -- "Cooling" and "37%" -- or
        // "No Selection" and "0%" when nothing is selected.
        var item: EnergyGlobalDemandItem? = nil;
        if index >= 0, let data = series.dataSource, index < data.count {
            item = data[index] as? EnergyGlobalDemandItem;
        }
        CodeGenHelper.findByName(IgsPropertyEditorPropertyDescription.self, "SelectedSlice")!.primitiveValue = item == nil ? "No Selection" : (item!.category ?? "");
        CodeGenHelper.findByName(IgsPropertyEditorPropertyDescription.self, "SelectedSliceValue")!.primitiveValue = item == nil ? "0%" : String(format: "%.0f", item!.value) + "%";
    }
    //end eventHandler
}
