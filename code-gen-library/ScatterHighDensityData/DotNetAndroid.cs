
namespace Infragistics.Samples
{
    //begin data
    using System;
    using System.Collections.Generic;

    public class ScatterHighDensityItem
    {
        public double X { get; set; }
        public double Y { get; set; }
    }

    public class ScatterHighDensityData : List<ScatterHighDensityItem>
    {
        // What this data set draws from.
        private Func<double> nextDouble = new Random().NextDouble;

        public ScatterHighDensityData()
        {
            //begin testing
            // The test hosts install a seeded randomness source, so that every run on every platform
            // generates the same data.
            var source = Infragistics.Core.TestRandomness.Instance.TestRandomnessSource;
            if (source != null)
            {
                nextDouble = source.GetGenerator("ScatterHighDensityData").NextDouble;
            }
            //end testing
            var amount = 25000;

            Generate(amount / 2, 0, 0, 75000, 20000);
            Generate(amount / 4, 0, 0, 100000, 25000);
            Generate(amount / 8, 0, 0, 150000, 30000);
            Generate(amount / 8, 0, 0, 200000, 75000);
        }

        public void Generate(int count, int centerX, int centerY, int spreadX, int spreadY) {

            for (var i = 0; i <= count; i++)
            {
                var rangeX = nextDouble() * spreadX;
                var rangeY = nextDouble() * spreadY;
                var prop = nextDouble();
                var flip = 1;

                if (prop < .25) {
                    rangeX *= flip;
                    rangeY *= flip;
                }
                else if (prop >= .25 && prop < .5) {
                    rangeX *= - flip;
                    rangeY *= flip;
                }
                else if (prop >= .5 && prop < .75) {
                    rangeX *= flip;
                    rangeY *= - flip;
                }
                else {
                    rangeX *= - flip;
                    rangeY *= - flip;
                }

                var dispersionX = nextDouble() + 0.12;
                var dispersionY = nextDouble() + 0.12;
                var x = Math.Round(centerX + (rangeX * dispersionX));
                var y = Math.Round(centerY + (rangeY * dispersionY));

                Add(new ScatterHighDensityItem { X = x, Y = y });
            }
        }
    }
    //end data
}
