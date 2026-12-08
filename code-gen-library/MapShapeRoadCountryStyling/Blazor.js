//begin eventHandler
igRegisterScript("MapShapeRoadCountryStyling", (o, e) => {
    // highways (RoadType 1) and roads (RoadType 2) are drawn in the colour of the country they are
    // in, read from the Country field of the DBF file; every other record is left out of the map.
    // The event covers a range of items rather than one, so the record is asked for by index.
    var record = e.getItems(e.startIndex, e.endIndex)[0];
    var roadType = record.getFieldValue("RoadType");
    var country = record.getFieldValue("Country");
    e.strokeThickness = 2;
    if (roadType != 1 && roadType != 2) {
        e.opacity = 0;
    } else if (country == "CAN") {
        e.stroke = "rgba(252, 32, 32, 0.9)";
        e.opacity = 1;
    } else if (country == "USA") {
        e.stroke = "rgba(3, 121, 231, 0.9)";
        e.opacity = 1;
    } else if (country == "MEX") {
        e.stroke = "rgba(14, 194, 14, 0.9)";
        e.opacity = 1;
    } else {
        e.opacity = 0;
    }
}, false);
//end eventHandler
