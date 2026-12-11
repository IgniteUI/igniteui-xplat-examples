//begin imports
import { IgxGridLayoutComponent } from 'igniteui-angular-core';
//end imports

import { CodeGenHelper } from 'igniteui-angular-core';

export class DataGridTemplateGridLayout {
    //begin eventHandler
    public dataGridTemplateGridLayout(s: any, args: any): void {
        // Each template cell shows a grid layout, the app's own content, made in the cell's host element once;
        // the cell keeps it as it is reused.
        const content = args.content as HTMLDivElement;
        if (content.childElementCount !== 1 || content.children[0].tagName.toLowerCase() !== "igx-grid-layout") {
            const host = document.createElement("igx-grid-layout");
            content.replaceChildren(host);
            CodeGenHelper.createComponent(IgxGridLayoutComponent, host);
        }
    }
    //end eventHandler
}
