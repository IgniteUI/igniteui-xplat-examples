//begin imports
//end imports

//begin data
//begin testing
import { TestRandomness } from 'igniteui-webcomponents-core';
//end testing
export class ScatterHighDensityItem {
    public X: number;
    public Y: number;
}

export class ScatterHighDensityData extends Array<ScatterHighDensityItem> {

    // What this data set draws from.
    private nextDouble: () => number = Math.random;

    public constructor() {
        super();
        //begin testing
        // The test hosts install a seeded randomness source, so that every run on every platform
        // generates the same data.
        const source = TestRandomness.instance.testRandomnessSource;
        if (source != null) {
            const generator = source.getGenerator("ScatterHighDensityData");
            this.nextDouble = () => generator.nextDouble();
        }
        //end testing
        var amount = 25000;
        this.generate(amount / 2, 0, 0, 75000, 20000);
        this.generate(amount / 4, 0, 0, 100000, 25000);
        this.generate(amount / 8, 0, 0, 150000, 30000);
        this.generate(amount / 8, 0, 0, 200000, 75000);
    }

    public generate(count: number,
        centerX: number, centerY: number,
        spreadX: number, spreadY: number) {

        for (let i = 0; i <= count; i++)
        {
            let rangeX = this.nextDouble() * spreadX;
            let rangeY = this.nextDouble() * spreadY;
            const flip = 1;
            const prop = this.nextDouble();
            if (prop < .25) {
                rangeX *= flip;
                rangeY *= flip;
            }
            else if (prop >= .25 && prop < .5) {
                rangeX *= -flip;
                rangeY *= flip;
            }
            else if (prop >= .5 && prop < .75) {
                rangeX *= flip;
                rangeY *= -flip;
            }
            else {
                rangeX *= -flip;
                rangeY *= -flip;
            }
            const dispersionX = this.nextDouble() + 0.12;
            const dispersionY = this.nextDouble() + 0.12;
            var item = new ScatterHighDensityItem();
            item.X = Math.round(centerX + (rangeX * dispersionX));
            item.Y = Math.round(centerY + (rangeY * dispersionY));
            this.push(item);
        }
    }
}
//end data