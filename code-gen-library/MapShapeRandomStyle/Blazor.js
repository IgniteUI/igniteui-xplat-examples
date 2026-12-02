//begin eventHandler
// Cache by series and record so redraws keep each country's first chosen color.
const randomShapeColors = new WeakMap();
igRegisterScript("MapShapeRandomStyle", (sender, args) => {
    let state = randomShapeColors.get(sender);
    if (!state) {
        // What this series' colors are drawn from. Unseeded, except that the test hosts install a
        // seeded randomness source, so that every run gives each country the same color.
        state = { colors: new WeakMap(), nextDouble: Math.random };
        //begin testing
        const generator = igTestRandomnessGenerator("MapShapeRandomStyle");
        if (generator) {
            state.nextDouble = () => generator.nextDouble();
        }
        //end testing
        randomShapeColors.set(sender, state);
    }
    const colors = state.colors;
    const record = args.getItems(args.startIndex, args.endIndex)[0];
    let fill = colors.get(record);
    if (!fill) {
        const palette = ["#8C23D1", "#0E9759", "#B4D336", "#F2A464", "#D74545", "DodgerBlue"];
        fill = palette[Math.round(state.nextDouble() * (palette.length - 1))];
        colors.set(record, fill);
    }
    args.fill = fill;
    args.stroke = "Black";
    args.strokeThickness = 0.5;
    args.opacity = 1;
}, false);
//end eventHandler
