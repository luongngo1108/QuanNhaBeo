import { prop, required } from "@rxweb/reactive-form-validators";

export class TableModel {
    @prop()
    id: string;
    @prop()
    @required()
    tableName: string;
    @prop()
    tableCode: string;
    @prop()
    capacity: number = 4;
    @prop()
    status: string = 'Available';
    @prop()
    @required()
    branchId: string;
    branch?: { id: string; name: string; };
}
