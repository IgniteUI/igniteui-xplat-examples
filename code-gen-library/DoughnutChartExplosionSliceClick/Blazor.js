// The chart consumes the event argument before the event returns.
registerScript("DoughnutChartExplosionSliceClick", function (sender, args) {
    args.isExploded = !args.isExploded;
});
