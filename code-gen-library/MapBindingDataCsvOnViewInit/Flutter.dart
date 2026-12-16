//begin imports
import 'dart:ui' as ui;
import 'package:igniteui_flutter_maps/src/igf-geographic-map.dart' show IgfGeographicMapState;
//end imports

// Declared by the MapDensityCsvData supporting item, which this item requires: in a generated sample
// those declarations are written beside the component, so there is no import of them there.
import './MapDensityCsvData.dart' show MapDensityCsvData;

import 'package:igniteui_flutter_library/libraryManager.dart' show CodeGenHelper;

class MapBindingDataCsvOnViewInit {
    //begin eventHandler
    //Flutter: Action
    void mapBindingDataCsvOnViewInit() {
        final map = CodeGenHelper.getDescription<IgfGeographicMapState>('content')!;
        final loader = CodeGenHelper.getSharedSupporting<MapDensityCsvData>('MapDensityCsvData')!;
        loader.load(map, 'https://static.infragistics.com/xplatform/data/UsaCitiesPopulation.csv',
            latitudeColumn: 1, longitudeColumn: 2, populationColumn: 3,
            geographicBounds: ui.Rect.fromLTWH(-130, 15, 65, 35),
            workChannel: 'Sample.MapBindingDataCsvOnViewInit.Load');
    }
    //end eventHandler
}
