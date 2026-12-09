import { computed, Service } from '@angular/core';
import { IProduct } from './product.model';
import { httpResource, HttpResourceRef } from '@angular/common/http';

@Service()
export class ProductsService {
    private resource: HttpResourceRef<IProduct[] | undefined> = httpResource(() => '/api/products');
    getProducts() {
        return computed(() => this.resource.value() ?? []); // it works like a cache, it will not make a new request if the value is already cached. It will only make a new request if the value is null or undefined.
        // return allProducts;
    }
}
