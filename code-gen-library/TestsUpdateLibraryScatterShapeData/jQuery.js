//begin imports
//end imports

// Adds or removes the shape items of library data (TestScatterShapeData9, say), as the other platforms'
// updaters do. The options are the host's JsonDictionaryObject; the data is given back as a new array so
// the chart is given it again.
class TestsUpdateLibraryScatterShapeData {
    //begin eventHandler
    testsUpdateLibraryScatterShapeData(origData, options) {
        var data = origData ? origData.slice(0) : [];
        switch (options.getString("updateType")) {
            case "addItems":
                return this.addItems(data, options.item("newData"));
            case "removeItems":
                return this.removeItems(data, options.item("indexes"));
        }
        return null;
    }

    removeItems(data, itemsToRemove) {
        var indexes = itemsToRemove.items ? itemsToRemove.items().map(function (v) { return v.value(); }) : [itemsToRemove.value()];
        for (var i = 0; i < indexes.length; i++) {
            data.splice(parseInt(indexes[i], 10), 1);
        }
        return data;
    }

    addItems(data, newData) {
        var items = newData.items ? newData.items() : [newData];
        // The items already there say how a shape's points are held: in rings (an array of arrays of
        // points), or as one array of points.
        var first = data.length > 0 ? data[0] : null;
        var ringed = first && first.Points && first.Points.length > 0 && Array.isArray(first.Points[0]);
        for (var i = 0; i < items.length; i++) {
            data.push(this.toItem(items[i], ringed));
        }
        return data;
    }

    toItem(obj, ringed) {
        var ret = {};
        var keys = obj.getKeys();
        for (var i = 0; i < keys.length; i++) {
            var key = keys[i];
            if (key == "Points") {
                var points = obj.item("Points").items().map(function (p) {
                    return { x: p.getNumber("X"), y: p.getNumber("Y") };
                });
                ret.Points = ringed ? [points] : points;
            } else {
                ret[key] = obj.getNumber(key);
            }
        }
        return ret;
    }
    //end eventHandler
}
