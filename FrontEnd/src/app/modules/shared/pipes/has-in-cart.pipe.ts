import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'hasInCart'
})
export class HasInCartPipe implements PipeTransform {
  transform(cartItems: any[], dishId: string): boolean {
    if (!cartItems || !dishId) return false;
    return cartItems.some(item => item.dish.id === dishId);
  }
}
