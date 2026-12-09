import { Component, signal, input, inject } from '@angular/core';
import { IProduct } from '../product.model';
import { CurrencyPipe, NgClass } from '@angular/common';
import { CartService } from '../cart.service';

@Component({
  imports: [CurrencyPipe, NgClass],
  selector: 'bot-product-details',
  styleUrl: './product-details.component.css',
  templateUrl: './product-details.component.html',
})
export class ProductDetailsComponent {
  private cartService = inject(CartService);
  product = input.required<IProduct>();
  availableInventory = signal(3);

  getImageUrl(product: IProduct) {
    return '/images/robot-parts/' + product.imageName;
  }

  addToCart(event: MouseEvent) {
    // setTimeout(() => {
    //   // this.availableInventory.set(2);//Simple way to update the value and Angular detects a change
    //   this.availableInventory.update((currentValue) => currentValue - 1); //Better way to update the value and Angular detects a change
    // }, 3000);
    // console.log(event);

    setTimeout(() => this.availableInventory.update((currentValue) => currentValue - 1), 100);
    this.cartService.addToCart(this.product());
  }
}
