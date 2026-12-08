//begin imports
import { IgcAssigningShapeStyleEventArgs } from 'igniteui-webcomponents-charts';
import { IgcShapefileRecord } from 'igniteui-webcomponents-core';
//end imports

export class MapShapeRoadCountryStyling {

    //begin eventHandler
    public mapShapeRoadCountryStyling(sender: any, args: IgcAssigningShapeStyleEventArgs): void {
        // highways (RoadType 1) and roads (RoadType 2) are drawn in the colour of the country they are
        // in, read from the Country field of the DBF file; every other record is left out of the map.
        // The event covers a range of items rather than one, so the record is asked for by index.
        var record = args.getItems(args.startIndex, args.endIndex)[0] as IgcShapefileRecord;
        var roadType = record.getFieldValue("RoadType");
        var country = record.getFieldValue("Country");

        args.strokeThickness = 2;
        if (roadType != 1 && roadType != 2) {
            args.opacity = 0;
        } else if (country == "CAN") {
            args.stroke = "rgba(252, 32, 32, 0.9)";
            args.opacity = 1;
        } else if (country == "USA") {
            args.stroke = "rgba(3, 121, 231, 0.9)";
            args.opacity = 1;
        } else if (country == "MEX") {
            args.stroke = "rgba(14, 194, 14, 0.9)";
            args.opacity = 1;
        } else {
            args.opacity = 0;
        }
    }
    //end eventHandler
}
