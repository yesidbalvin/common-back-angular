import { Service, signal } from '@angular/core';
import { IProduct } from './product.model';

@Service()
export class CartService {
    cart = signal<IProduct[]>([]); //Make it updatable and Angular detects a change. If we use a simple array, Angular will not detect a change and the cart component will not be updated.
    // cart: IProduct[] = [];

    addToCart(product: IProduct) {
        this.cart.update((currentCart) => [...currentCart, product]);
    }

    removeFromCart(product: IProduct) {
        this.cart.update((currentCart) => currentCart.filter(p => p.id !== product.id));
    }
}
