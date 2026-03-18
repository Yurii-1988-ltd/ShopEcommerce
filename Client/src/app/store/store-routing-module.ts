// store/store-routing.module.ts
import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import {StoreComponent} from './store/store.component';


const routes: Routes = [
  {
    path: '',
    component: StoreComponent
  },
  {
    path: 'product/:id',
    loadComponent: () =>
      import('./product-details/product-details.component')
        .then(m => m.ProductDetailsComponent)
  },
  {
    path: 'basket',
    loadComponent: () =>
      import('./basket/basket.component')
        .then(m => m.BasketComponent)
  }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class StoreRoutingModule {}
