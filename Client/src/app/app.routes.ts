import {UnAuthenticated} from './core/un-authenticated/un-authenticated';
import {ServerError} from './core/server-error/server-error';
import {NotFound} from './core/not-found/not-found';
import {HomeComponent} from './home/home.component';
import {Routes} from '@angular/router';

export const routes: Routes = [
  { path: '', component: HomeComponent },

  // ========== Admin ==========
  {
    path: 'admin',
    loadChildren: () =>
      import('./admin/admin.routes').then(m => m.ADMIN_ROUTES)
  },

  // ========== Auth ==========
  {
    path: 'auth',
    children: [
      {
        path: 'login',
        loadComponent: () =>
          import('./auth/login/login.component').then(m => m.LoginComponent)
      },
      {
        path: 'register',
        loadComponent: () =>
          import('./auth/register/register.component').then(m => m.RegisterComponent)
      },
      {
        path: 'forgot-password',
        loadComponent: () =>
          import('./auth/forgot-password/forgot-password.component').then(m => m.ForgotPasswordComponent)
      },
      {
        path: 'reset-password',
        loadComponent: () =>
          import('./auth/reset-password/reset-password.component').then(m => m.ResetPasswordComponent)
      }
    ]
  },

  // ========== Store ==========
  { path: 'store', loadChildren: () => import('./store/store.module').then(m => m.StoreModule) },
  /*{
    path: 'product/:id',
    loadComponent: () =>
      import('./store/product-details/product-details.component').then(m => m.ProductDetailsComponent)
  },
  {
    path: 'store/basket',
    loadComponent: () => import('./store/basket/basket.component').then(m => m.BasketComponent)
  },*/

  // ========== Errors ==========
  { path: 'server-error', component: ServerError },
  { path: 'unauthenticated', component: UnAuthenticated },

  // ========== Wildcard ==========
  { path: '**', component: NotFound }
];
