import { bootstrapApplication } from '@angular/platform-browser';
import { importProvidersFrom } from '@angular/core';
import 'zone.js';

import { AppComponent } from './app/app.component';
import { provideRouter } from '@angular/router';
import { routes } from './app/app.routes';

import { provideHttpClient, withInterceptors } from '@angular/common/http';

import { LucideAngularModule, LayoutDashboard, Users, Package, ShoppingCart } from 'lucide-angular';

import { AuthInterceptor } from './app/core/interceptors/auth.interceptor';

bootstrapApplication(AppComponent, {
  providers: [
    provideRouter(routes),

    provideHttpClient(
      withInterceptors([AuthInterceptor])
    ),

    // ✅ вот правильный способ для NgModule версии
    importProvidersFrom(
      LucideAngularModule.pick({
        LayoutDashboard,
        Users,
        Package,
        ShoppingCart
      })
    )
  ]
}).catch(err => console.error(err));
