//begin imports
//end imports

export class DataGridTemplateGridLayout {
    //begin eventHandler
    public dataGridTemplateGridLayout(s: any, args: any): void {
        // Each template cell shows a grid layout, the app's own content.
        const content = args.content as HTMLDivElement;
        if (content.childElementCount !== 1 || content.children[0].tagName.toLowerCase() !== "igc-grid-layout") {
            content.replaceChildren(document.createElement("igc-grid-layout"));
        }
    }
    //end eventHandler
}
