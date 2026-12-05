//begin imports
//end imports

public class EditorChangeToggleCategoryChartMarkers {
    //begin eventHandler
    public func editorChangeToggleCategoryChartMarkers(sender: Any?, args: IgsPropertyEditorPropertyDescriptionChangedEventArgs?) {
        // Checked shows a circle on every point; unchecked takes the markers away.
        guard let chart = CodeGenHelper.getDescription(IgsCategoryChart.self, "content") else { return }
        let visible = (args?.newValue as? Bool) ?? false
        let markers = IgsMarkerTypeCollection()
        markers.add(item: visible ? IgsMarkerType.circle : IgsMarkerType.none)
        chart.markerTypes = markers
    }
    //end eventHandler
}
