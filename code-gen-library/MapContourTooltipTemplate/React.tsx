//begin imports
//end imports

export class MapContourTooltipTemplate {
//begin template
//begin content
    public mapContourTooltipTemplate = (props: { dataContext: any }) => {
        // A contour line has no data item of its own: what the series hands the tooltip is the
        // value the hovered line is drawn at, which here is a temperature.
        const value = props.dataContext.item;
        if (value == null) {
            return <div />;
        }
        return (
            <div className="tooltipBox">
                <div className="tooltipRow">
                    <div className="tooltipLbl">Temperature:</div>
                    <div className="tooltipVal">{value.toFixed(1) + "°C"}</div>
                </div>
            </div>
        );
    }
//end content
//end template
}
