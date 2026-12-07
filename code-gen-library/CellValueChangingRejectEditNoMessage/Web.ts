//begin imports
//end imports

export class CellValueChangingRejectEditNoMessage {
    //begin eventHandler
    public cellValueChangingRejectEditNoMessage(sender: any, args: any): void {
        sender.rejectEdit(args.editID);
    }
    //end eventHandler
}
