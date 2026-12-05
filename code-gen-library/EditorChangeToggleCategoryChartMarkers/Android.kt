//begin imports
import com.infragistics.mobile.controls.IgaPropertyEditorPropertyDescriptionChangedEventArgs
import com.infragistics.mobile.controls.IgaCategoryChart
import com.infragistics.mobile.controls.IgaMarkerType
import com.infragistics.mobile.controls.IgaMarkerTypeCollection
//end imports

import com.infragistics.mobile.controls.CodeGenHelper

public class EditorChangeToggleCategoryChartMarkers {
    //begin eventHandler
    public fun editorChangeToggleCategoryChartMarkers(sender: Any?, args: IgaPropertyEditorPropertyDescriptionChangedEventArgs?) {
        // Checked shows a circle on every point; unchecked takes the markers away.
        val chart = CodeGenHelper.getDescription<IgaCategoryChart>("content")!!
        val visible = args?.newValue == true
        val markers = IgaMarkerTypeCollection()
        markers.add(if (visible) IgaMarkerType.CIRCLE else IgaMarkerType.NONE)
        chart.markerTypes = markers
    }
    //end eventHandler
}
