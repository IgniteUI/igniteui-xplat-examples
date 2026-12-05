//begin imports
import 'dart:ui' as ui;
import 'package:flutter/widgets.dart' as flutterWidgets;
import 'package:igniteui_flutter_core/src/ChartToolTipAdapter.dart' show ChartToolTipUpdatingEventArgs;
import 'package:igniteui_flutter_core/src/reflection.dart' show IReflectableData;
import 'package:igniteui_flutter_maps/src/igf-geographic-polyline-series.dart' show IgfGeographicPolylineSeriesState;
import 'package:igniteui_flutter_maps/src/igf-geographic-symbol-series.dart' show IgfGeographicSymbolSeriesState;
import 'package:igniteui_flutter_library/libraryManager.dart' show CodeGenHelper;
//end imports

class MapBindingMultipleSourcesTooltipsOnViewInit
{
//begin eventHandler
    //Flutter: Action
    void mapBindingMultipleSourcesTooltipsOnViewInit() {
        // Each of the map's three data sources gets a tooltip that tells what its shapes stand for. A
        // Flutter widget is immutable, so each series is handed new content each time it asks for it.

        // a flight: the two cities it connects, how far apart they are, how long it takes and how many fly it
        var lineSeries = CodeGenHelper.findByName<IgfGeographicPolylineSeriesState>("lineSeries")!;
        lineSeries.chartToolTipUpdating = (Object? sender, ChartToolTipUpdatingEventArgs args) {
            var flight = args.currentData?.item as IReflectableData?;
            if (flight == null) {
                return;
            }
            var origin = flight.getValue("Origin") as IReflectableData;
            var dest = flight.getValue("Dest") as IReflectableData;
            args.currentView = createTooltipContent(const ui.Color.fromARGB(255, 151, 7, 7),
                origin.getValue("Name").toString() + " - " + dest.getValue("Name").toString(), <String>[
                "Distance:", (flight.getValue("Distance") as num).toStringAsFixed(0) + " km",
                "Duration:", (flight.getValue("Time") as num).toStringAsFixed(1) + " h",
                "Passengers:", (flight.getValue("Passengers") as num).toStringAsFixed(0)
            ]);
        };

        // a meridian or a parallel: which one it is
        var gridSeries = CodeGenHelper.findByName<IgfGeographicPolylineSeriesState>("gridSeries")!;
        gridSeries.chartToolTipUpdating = (Object? sender, ChartToolTipUpdatingEventArgs args) {
            var gridline = args.currentData?.item as IReflectableData?;
            if (gridline == null) {
                return;
            }
            var degree = (gridline.getValue("Degree") as num).abs().toStringAsFixed(1);
            args.currentView = createTooltipContent(null,
                degree + "°" + gridline.getValue("Direction").toString(), <String>[]);
        };

        // an airport: the city, its country, how many people live there and how many flights land there
        var symbolSeries = CodeGenHelper.findByName<IgfGeographicSymbolSeriesState>("symbolSeries")!;
        symbolSeries.chartToolTipUpdating = (Object? sender, ChartToolTipUpdatingEventArgs args) {
            var airport = args.currentData?.item as IReflectableData?;
            if (airport == null) {
                return;
            }
            args.currentView = createTooltipContent(null, "City: " + airport.getValue("Name").toString(), <String>[
                "Country:", airport.getValue("Country").toString(),
                "Population:", (airport.getValue("Pop") as num).toStringAsFixed(1) + " M",
                "Flights:", (airport.getValue("Flights") as num).toStringAsFixed(0)
            ]);
        };
    }

    /// A tooltip's content: a bold title, in the given colour when there is one, over a row for each
    /// label and value pair, with the value beside its label.
    flutterWidgets.Widget createTooltipContent(ui.Color? titleColor, String title, List<String> labelsAndValues) {
        var lines = <flutterWidgets.Widget>[
            flutterWidgets.Padding(
                padding: flutterWidgets.EdgeInsets.only(bottom: labelsAndValues.isEmpty ? 0 : 4),
                child: flutterWidgets.Text(title,
                    style: flutterWidgets.TextStyle(fontWeight: flutterWidgets.FontWeight.bold, color: titleColor)))
        ];
        for (var i = 0; i + 1 < labelsAndValues.length; i += 2) {
            lines.add(flutterWidgets.Row(mainAxisSize: flutterWidgets.MainAxisSize.min, children: [
                flutterWidgets.SizedBox(width: 80, child: flutterWidgets.Text(labelsAndValues[i])),
                flutterWidgets.Text(labelsAndValues[i + 1])
            ]));
        }
        return flutterWidgets.Padding(
            padding: const flutterWidgets.EdgeInsets.all(5),
            child: flutterWidgets.Column(
                mainAxisSize: flutterWidgets.MainAxisSize.min,
                crossAxisAlignment: flutterWidgets.CrossAxisAlignment.start,
                children: lines));
    }
//end eventHandler
}
