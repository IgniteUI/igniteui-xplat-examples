//begin imports
//end imports

//begin data
// As the other platforms' TestScatterShapeData8 (a list of shapes, each a list of points), in the form the
// chart takes a shape: its rings (arrays of points), each shape here being one ring.
class TestScatterShapeData8 extends Array {
    constructor() {
        const newItems = [
            [[{"x":10,"y":10}, {"x":10,"y":40}, {"x":40,"y":40}, {"x":40,"y":10}]],
            [[{"x":60,"y":10}, {"x":60,"y":40}, {"x":90,"y":40}, {"x":90,"y":10}]],
            [[{"x":10,"y":60}, {"x":10,"y":90}, {"x":40,"y":90}, {"x":40,"y":60}]],
            [[{"x":60,"y":60}, {"x":60,"y":90}, {"x":90,"y":90}, {"x":90,"y":60}]]];

        super(...newItems.slice(0));
    }
}
//end data
