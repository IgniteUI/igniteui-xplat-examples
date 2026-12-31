//begin imports
//end imports

export class TestsReorderLibraryData {
    //begin eventHandler
    // Returns a new array holding the same items as the reference's current data, arranged in
    // the "order" option: entry i of the result is item order[i] of the current data. The items
    // are not copied, so anything that tracks them by identity (selection or pinning without a
    // primary key) still refers to them once the new array is assigned in place of the old one.
    // The host passes the options as a JsonDictionaryObject.
    public testsReorderLibraryData(origData: any[], options: any): any {
        const order = options.item("order");
        if (origData == null || order == null || order.items == null) {
            throw new Error("TestsReorderLibraryData needs the current data and an order array");
        }
        const ret: any[] = [];
        for (const entry of order.items) {
            ret.push(origData[parseInt(entry.value.toString(), 10)]);
        }
        return ret;
    }
    //end eventHandler
}
