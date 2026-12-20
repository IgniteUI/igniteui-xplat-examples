//begin imports
using Infragistics.Maui.Controls;
using Infragistics.Portable.Description;
using Infragistics.Maui.Controls.Layouts;
using Infragistics.Maui.Controls.Charts;
using System;
//end imports

public class EditorChangeUpdateMarkerType
{

    //begin eventHandler
    //Maui: Infragistics.Maui.Controls.Layouts.PropertyEditorPropertyDescriptionChangedEventHandler
    public void EditorChangeUpdateMarkerType(object sender, PropertyEditorPropertyDescriptionChangedEventArgs args)
    {
        var item = (PropertyEditorPropertyDescription)sender;
        var value = (string)item.PrimitiveValue;
        var chart = CodeGenHelper.GetDescription<XamCategoryChart>("content");
       
        var markerVal = (MarkerType)Enum.Parse(typeof(MarkerType), value);
        // MAUI's chart holds no marker list until one is given to it, so the one-entry list is handed
        // over whole rather than edited in place.
        var markerTypes = new MarkerTypeCollection();
        markerTypes.Add(markerVal);
        chart.MarkerTypes = markerTypes;
    }
    //end eventHandler
}
