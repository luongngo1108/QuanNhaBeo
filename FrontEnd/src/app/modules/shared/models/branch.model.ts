import { prop, required } from "@rxweb/reactive-form-validators";

export class BranchModel {
    @prop()
    id: string;
    @prop()
    @required()
    name: string;
    @prop()
    address: string;
    @prop()
    phone: string;
    @prop()
    description: string;
    @prop()
    isActive: boolean = true;
}
