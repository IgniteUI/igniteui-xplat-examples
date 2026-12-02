//begin imports
import { IgrDataGrid, IgrTemplateColumn, IgrTemplateCellUpdatingEventArgs } from 'igniteui-react-data-grids';
//end imports

import { CodeGenHelper } from 'igniteui-react-core';

export class DataGridDeleteRowButtonTemplate {
    //begin eventHandler
    public dataGridDeleteRowButtonTemplate(s: IgrTemplateColumn, args: IgrTemplateCellUpdatingEventArgs): void {
        const content = args.content as HTMLDivElement;
        if (content.childElementCount === 0) {
            const button = document.createElement("button") as HTMLButtonElement;
            button.innerText = "Delete";
            button.onclick = (event: MouseEvent) => {
                const grid = CodeGenHelper.getDescription<IgrDataGrid>("content");
                const btn = event.currentTarget as HTMLButtonElement;
                const viewIndex = parseInt(btn.id);
                const rowItem = grid.actualDataSource.getItemAtIndex(viewIndex);
                grid.removeItem(rowItem);
            };
            content.appendChild(button);
        }

        const button = content.children[0] as HTMLButtonElement;
        button.disabled = args.cellInfo.isDeleted;
        button.id = args.cellInfo.dataRow.toString();
    }
    //end eventHandler
}
