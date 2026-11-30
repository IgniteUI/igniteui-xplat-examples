//begin imports
//end imports

//begin data
@objcMembers
public class ScatterHighDensityItem: NSObject {
    public var x: Double = 0.0
    public var y: Double = 0.0
}

public class ScatterHighDensityData: ArrayList<ScatterHighDensityItem> {

    // What this data set draws from.
    private var nextDouble: () -> Double = { Double.random(in: 0...1) }

    public init() {
        super.init();
        //begin testing
        // The test hosts install a seeded randomness source, so that every run on every platform
        // generates the same data.
        if let generator = TestRandomness.instance?.testRandomnessSource?.getGenerator(randomnessFunction: "ScatterHighDensityData") {
            self.nextDouble = { generator.nextDouble() }
        }
        //end testing
        let amount = 25000
        self.generate(count: amount / 2, centerX: 0.0, centerY: 0.0, spreadX: 75000.0, spreadY: 20000.0)
        self.generate(count: amount / 4, centerX: 0.0, centerY: 0.0, spreadX: 100000.0, spreadY: 25000.0)
        self.generate(count: amount / 8, centerX: 0.0, centerY: 0.0, spreadX: 150000.0, spreadY: 30000.0)
        self.generate(count: amount / 8, centerX: 0.0, centerY: 0.0, spreadX: 200000.0, spreadY: 75000.0)
    }

    public required init(arrayLiteral: ScatterHighDensityItem...) {
        super.init(array: arrayLiteral);
    }

    public func generate(count: Int,
                         centerX: Double, centerY: Double,
                         spreadX: Double, spreadY: Double) {

        for _ in 0...count {
            var rangeX = self.nextDouble() * spreadX
            var rangeY = self.nextDouble() * spreadY
            let prop = self.nextDouble()

            switch prop {
            case ..<0.25:
                break
            case ..<0.5:
                rangeX *= -1
            case ..<0.75:
                rangeY *= -1
            default:
                rangeX *= -1
                rangeY *= -1
            }

            let dispersionX = self.nextDouble() + 0.12
            let dispersionY = self.nextDouble() + 0.12

            let item = ScatterHighDensityItem()
            item.x = centerX + (rangeX * dispersionX)
            item.y = centerY + (rangeY * dispersionY)

            self.add(item: item)
        }
    }
}
//end data
