//begin imports
import 'dart:ui' as ui;
import 'package:igniteui_flutter_maps/src/igf-geographic-map.dart' show IgfGeographicMapState;
//end imports

// Declared by the MapDensityCsvData supporting item, which this item requires: in a generated sample
// those declarations are written beside the component, so there is no import of them there.
import './MapDensityCsvData.dart' show MapDensityCsvData;

import 'package:igniteui_flutter_library/libraryManager.dart' show CodeGenHelper;

class MapTypeScatterDensitySeriesOnViewInit {
    //begin eventHandler
    //Flutter: Action
    void mapTypeScatterDensitySeriesOnViewInit() {
        final map = CodeGenHelper.getDescription<IgfGeographicMapState>('content')!;
        final loader = CodeGenHelper.getSharedSupporting<MapDensityCsvData>('MapDensityCsvData')!;
        loader.load(map, 'https://static.infragistics.com/xplatform/data/AusPlaces.csv',
            latitudeColumn: 2, longitudeColumn: 1,
            geographicBounds: ui.Rect.fromLTWH(110, -45, 45, 35),
            workChannel: 'Sample.MapTypeScatterDensitySeriesOnViewInit.Load');
    }
    //end eventHandler
}
