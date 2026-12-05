//begin imports
import { IgcCategoryChartComponent } from 'igniteui-webcomponents-charts';
//end imports

//begin supportingTypes
// A window onto a series that keeps arriving: every tick appends one reading and drops the oldest,
// so the line scrolls without the collection growing. The chart is told about each end separately --
// an insert at the tail and a remove at the head -- which is what lets it move a chart of this size
// without rebuilding it.
//
// Five controls drive one running chart between them: start and stop, how often it ticks, how many
// points it holds, and generating a fresh set. Each is a separate entry point, so they share this one
// instance, which each asks for by name, and through it the same data and the same timer.
//
// The chart is handed in rather than looked up here: each entry point looks it up itself and passes it
// to the method that needs it.
export class CategoryChartFrequencyItem {
    public Label: string;
    public Value: number;
}

export class CategoryChartFrequency {

    public points: number = 100000;
    public refreshMilliseconds: number = 10;
    public running: boolean = false;

    private chart: IgcCategoryChartComponent | null = null;
    private data: CategoryChartFrequencyItem[] = [];
    private index: number = 0;
    private timer: ReturnType<typeof setInterval> | null = null;

    public generate(chart: IgcCategoryChartComponent): void {
        this.chart = chart;
        this.data = [];
        var value = 100;
        for (var i = 0; i <= this.points; i++) {
            value += Math.random() * 4.0 - 2.0;
            var item = new CategoryChartFrequencyItem();
            item.Label = i.toString();
            item.Value = Math.round(value);
            this.data.push(item);
        }
        this.index = this.data.length;
        chart.dataSource = this.data;
    }

    public toggle(): void {
        this.running = !this.running;
    }

    // What the start/stop button reads: what it will do next, so Start while the chart is still and
    // Stop while it moves.
    public runningText(): string {
        return this.running ? "Stop" : "Start";
    }

    // The refresh interval in seconds, to the millisecond: 10 ms reads 0.010s.
    public refreshText(): string {
        return (this.refreshMilliseconds / 1000).toFixed(3) + "s";
    }

    public pointsText(): string {
        return this.toShortString(this.points);
    }

    // A large count to a tenth of its thousands or millions: 100000 reads 100k, 1250000 reads 1.3m.
    public toShortString(largeValue: number): string {
        if (largeValue >= 1000000) {
            return (Math.round(largeValue / 100000) / 10) + "m";
        }
        if (largeValue >= 1000) {
            return (Math.round(largeValue / 100) / 10) + "k";
        }
        return Math.round(largeValue).toString();
    }

    // Restarted rather than adjusted, because the interval is fixed when the timer is created.
    public restartTimer(chart: IgcCategoryChartComponent): void {
        this.chart = chart;
        if (this.timer !== null) {
            clearInterval(this.timer);
        }
        this.timer = setInterval(
            () => this.tick(), this.refreshMilliseconds);
    }

    public stop(): void {
        this.running = false;
        if (this.timer !== null) {
            clearInterval(this.timer);
            this.timer = null;
        }
        this.chart = null;
        this.data = [];
    }

    private tick(): void {
        if (!this.running) {
            return;
        }
        var data = this.data;
        var chart = this.chart;
        if (chart == null) {
            return;
        }

        var previous = data[data.length - 1];
        var arrived = new CategoryChartFrequencyItem();
        arrived.Label = (++this.index).toString();
        arrived.Value = previous.Value + Math.random() * 4.0 - 2.0;

        var leaving = data[0];
        data.push(arrived);
        chart.notifyInsertItem(data, data.length - 1, arrived);
        data.shift();
        chart.notifyRemoveItem(data, 0, leaving);
    }
}
//end supportingTypes
