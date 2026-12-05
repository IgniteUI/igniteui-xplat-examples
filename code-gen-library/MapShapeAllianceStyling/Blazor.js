//begin eventHandler
igRegisterScript("MapShapeAllianceStyling", (o, e) => {
    // each country is coloured by the alliance it belongs to, read from the Alliance field of the
    // DBF file. The event covers a range of items rather than one, so the record is asked for by index.
    var record = e.getItems(e.startIndex, e.endIndex)[0];
    var alliance = record.getFieldValue("Alliance");
    if (alliance == "NATO") {
        e.fill = "rgb(32, 146, 252)";
    } else if (alliance == "SCO") {
        e.fill = "rgb(252, 32, 32)";
    } else if (alliance == "ARAB LEAGUE") {
        e.fill = "rgb(14, 194, 14)";
    } else {
        e.fill = "rgb(146, 146, 146)";
    }
    e.stroke = "black";
}, false);
//end eventHandler
