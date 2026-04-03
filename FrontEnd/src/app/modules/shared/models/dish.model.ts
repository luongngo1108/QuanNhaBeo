import { prop, required } from "@rxweb/reactive-form-validators";

export class DishModel {
    @prop()
    id: string;
    @prop()
    @required()
    dishName: string;
    @prop()
    dishCode: string;
    @prop()
    @required()
    price: number = 0;
    @prop()
    description: string;
    @prop()
    imageUrl: string;
    @prop()
    category: string;
    @prop()
    isAvailable: boolean = true;
}
