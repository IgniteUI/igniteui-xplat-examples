//begin imports
//end imports

export class MapCityTooltipTemplate {
//begin template
//begin content
    public mapCityTooltipTemplate = (props: { dataContext: any }) => {
        const item = props.dataContext.item;
        if (item == null) {
            return <div />;
        }
        // The city under the pointer, with the population its bubble is sized and coloured by
        // (in millions) and where it is, the coordinates as a map reader names them.
        const latitude = (value: number) => Math.abs(value).toFixed(1) + "°" + (value > 0 ? "N" : "S");
        const longitude = (value: number) => {
            const magnitude = Math.abs(value);
            return (magnitude < 100 ? magnitude.toFixed(1) : magnitude.toFixed(0)) + (value > 0 ? "°E" : "°W");
        };
        return (
            <div>
                <div className="tooltipTitle">{item.name}</div>
                <div className="tooltipBox">
                    <div className="tooltipRow">
                        <div className="tooltipLbl">Country:</div>
                        <div className="tooltipVal">{item.country}</div>
                    </div>
                    <div className="tooltipRow">
                        <div className="tooltipLbl">Population:</div>
                        <div className="tooltipVal">{item.population.toFixed(1) + " M"}</div>
                    </div>
                    <div className="tooltipRow">
                        <div className="tooltipLbl">Latitude:</div>
                        <div className="tooltipVal">{latitude(item.y)}</div>
                    </div>
                    <div className="tooltipRow">
                        <div className="tooltipLbl">Longitude:</div>
                        <div className="tooltipVal">{longitude(item.x)}</div>
                    </div>
                </div>
            </div>
        );
    }
//end content
//end template
}
