//begin imports
//end imports

export class DataGridPerformanceKpiStyleKey {
    //begin eventHandler
    public dataGridPerformanceKpiStyleKey(sender: any, args: any): void {
        const value = args.resolvedValue;
        if (value < 20.0) {
            args.styleKey = "kpi_red";
        } else if (value > 80.0) {
            args.styleKey = "kpi_green";
        }
    }
    //end eventHandler
}
