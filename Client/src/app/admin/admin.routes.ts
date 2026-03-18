import {Routes} from '@angular/router';
import {AdminLayoutComponent} from './layout/admin-layout/admin-layout.component';


export const ADMIN_ROUTES: Routes = [
  {
    path: '',
    component: AdminLayoutComponent,
    children:[
      {
        path:'',
        loadComponent:()=>
          import('./dashboard/dashboard.component')
            .then(c=>c.DashboardComponent)

      },
      {
        path:'users',
        loadComponent:()=>
          import('./users/users.component')
            .then(c=>c.UsersComponent)

      },
      {
        path: 'products',
        loadComponent:()=>
          import('./products/admin-products.component')
            .then(c=>c.ProductsComponent)
      },
      {
        path: 'orders',
        loadComponent:()=>
          import('./orders/orders.component')
            .then(o=>o.OrdersComponent)
      }
    ]
  }
]
