//begin imports
using Infragistics.Maui.Controls;
using Infragistics.Portable.Description;
using Infragistics.Maui.Controls.Layouts;
using Infragistics.Maui.Controls.Charts;
using System;
//end imports

public class EditorChangeUpdateValueLines
{

    //begin eventHandler
    //Maui: Infragistics.Maui.Controls.Layouts.PropertyEditorPropertyDescriptionChangedEventHandler
    public void EditorChangeUpdateValueLines(object sender, PropertyEditorPropertyDescriptionChangedEventArgs args)
    {
        var item = (PropertyEditorPropertyDescription)sender;
        var value = (string)item.PrimitiveValue;
        var chart = CodeGenHelper.GetDescription<XamCategoryChart>("content");
       
        var valueLineType = (ValueLayerValueMode)Enum.Parse(typeof(ValueLayerValueMode), value);
        // MAUI's chart holds no value-line list until one is given to it, so the one-entry list is
        // handed over whole rather than edited in place.
        var valueLines = new ValueModeCollection();
        valueLines.Add(valueLineType);
        chart.ValueLines = valueLines;
    }
    //end eventHandler
}
