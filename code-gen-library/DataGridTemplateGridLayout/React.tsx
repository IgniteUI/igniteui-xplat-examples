//begin imports
import * as React from 'react';
import { createRoot } from 'react-dom/client';
import { IgrGridLayout } from 'igniteui-react-core';
//end imports

export class DataGridTemplateGridLayout {
    //begin eventHandler
    public dataGridTemplateGridLayout(s: any, args: any): void {
        // Each template cell shows a grid layout, the app's own content, rendered into the cell's
        // host element once; the cell keeps it as it is reused.
        const content = args.content as any;
        if (!content.__gridLayoutRoot) {
            content.__gridLayoutRoot = createRoot(content);
            content.__gridLayoutRoot.render(<IgrGridLayout />);
        }
    }
    //end eventHandler
}
