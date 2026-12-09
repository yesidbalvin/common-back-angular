import { Routes } from '@angular/router';
import { CatalogComponent } from './catalog/catalog.component';
import { CartComponent } from './cart/cart.component';

export const routes: Routes = [
    // { path: '', component: CatalogComponent },//root level or homepage
    { path: '', redirectTo: '/catalog', pathMatch: 'full' },//root level or homepage CLEANER WAY
    { path: 'catalog', component: CatalogComponent },
    { path: 'cart', component: CartComponent }
];
