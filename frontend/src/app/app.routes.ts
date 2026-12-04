import { Routes } from '@angular/router';
import { authGuard, loginRedirectGuard } from './core/auth.guard';
import { DashboardPageComponent } from './features/dashboard/dashboard-page.component';
import { LoginPageComponent } from './features/login/login-page.component';
import { WorkOrderPageComponent } from './features/work-orders/work-order-page.component';

export const routes: Routes = [
  {
    path: 'login',
    canActivate: [loginRedirectGuard],
    component: LoginPageComponent,
  },
  {
    path: '',
    pathMatch: 'full',
    redirectTo: 'dashboard',
  },
  {
    path: 'dashboard',
    canActivate: [authGuard],
    component: DashboardPageComponent,
  },
  {
    path: 'work-orders/new',
    canActivate: [authGuard],
    component: WorkOrderPageComponent,
  },
  {
    path: 'work-orders/:id',
    canActivate: [authGuard],
    component: WorkOrderPageComponent,
  },
  {
    path: '**',
    redirectTo: 'dashboard',
  },
];
