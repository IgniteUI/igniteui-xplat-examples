//begin imports
import { IgcAssigningShapeStyleEventArgs } from 'igniteui-webcomponents-charts';
import { IgcShapefileRecord } from 'igniteui-webcomponents-core';
//end imports

export class MapShapeAllianceStyling {

    //begin eventHandler
    public mapShapeAllianceStyling(sender: any, args: IgcAssigningShapeStyleEventArgs): void {
        // each country is coloured by the alliance it belongs to, read from the Alliance field of the
        // DBF file. The event covers a range of items rather than one, so the record is asked for by index.
        var record = args.getItems(args.startIndex, args.endIndex)[0] as IgcShapefileRecord;
        var alliance = record.getFieldValue("Alliance");

        if (alliance == "NATO") {
            args.fill = "rgb(32, 146, 252)";
        } else if (alliance == "SCO") {
            args.fill = "rgb(252, 32, 32)";
        } else if (alliance == "ARAB LEAGUE") {
            args.fill = "rgb(14, 194, 14)";
        } else {
            args.fill = "rgb(146, 146, 146)";
        }
        args.stroke = "black";
    }
    //end eventHandler
}
