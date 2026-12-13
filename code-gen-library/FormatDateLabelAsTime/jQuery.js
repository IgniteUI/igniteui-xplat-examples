//begin imports
//end imports

// An axis formatLabel: the jQuery chart hands it each label's item and shows what it returns.
class FormatDateLabelAsTime {
    //begin eventHandler
    formatDateLabelAsTime(item) {
        let d;

        if (item instanceof Date) {
            d = item;
        } else if (typeof item === 'object' && item !== null && 'Date' in item) {
            d = new Date(item['Date']);
        } else {
            if (typeof item === 'number') {
                if (item >= Number.MIN_SAFE_INTEGER && item <= Number.MAX_SAFE_INTEGER) {
                    d = new Date(item);
                } else {
                    return item.toString();
                }
            } else if (typeof item === 'object' && item !== null) {
                const dateProp = item.constructor?.prototype?.Date || item['Date'];
                d = new Date(dateProp);
            } else {
                throw new Error("Unsupported item type");
            }
        }

        return d.toTimeString().split(' ')[0]; // "HH:mm:ss"
    }
    //end eventHandler
}
