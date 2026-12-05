//begin imports
//end imports

export class MapTemperatureTooltipTemplate {
//begin template
//begin content
    public mapTemperatureTooltipTemplate = (props: { dataContext: any }) => {
        const item = props.dataContext.item;
        if (item == null) {
            return <div />;
        }
        // The isotherm point under the pointer: the temperature it carries and where it is, the
        // coordinates as a map reader names them (hemisphere letters rather than signs).
        const latitude = (value: number) => Math.abs(value).toFixed(1) + "°" + (value > 0 ? "N" : "S");
        const longitude = (value: number) => {
            const magnitude = Math.abs(value);
            return (magnitude < 100 ? magnitude.toFixed(1) : magnitude.toFixed(0)) + (value > 0 ? "°E" : "°W");
        };
        return (
            <div className="tooltipBox">
                <div className="tooltipRow">
                    <div className="tooltipLbl">Temperature:</div>
                    <div className="tooltipVal">{item.value.toFixed(1) + "°C"}</div>
                </div>
                <div className="tooltipRow">
                    <div className="tooltipLbl">Latitude:</div>
                    <div className="tooltipVal">{latitude(item.lat)}</div>
                </div>
                <div className="tooltipRow">
                    <div className="tooltipLbl">Longitude:</div>
                    <div className="tooltipVal">{longitude(item.lon)}</div>
                </div>
            </div>
        );
    }
//end content
//end template
}
