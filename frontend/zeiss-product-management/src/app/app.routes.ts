import { Routes } from '@angular/router';
import { ProductCreate } from './features/products/pages/product-create/product-create';
import { ProductDetail } from './features/products/pages/product-detail/product-detail';
import { ProductEdit } from './features/products/pages/product-edit/product-edit';
import { ProductList } from './features/products/pages/product-list/product-list';

export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'products' },
  { path: 'products', component: ProductList },
  { path: 'products/new', component: ProductCreate },
  { path: 'products/:id', component: ProductDetail },
  { path: 'products/:id/edit', component: ProductEdit },
  { path: '**', redirectTo: 'products' },
];
