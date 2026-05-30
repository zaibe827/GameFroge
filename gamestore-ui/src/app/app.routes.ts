import { Routes } from '@angular/router';
import { adminGuard } from './core/guards/auth.guard';

export const routes: Routes = [
  { path: '', redirectTo: 'games', pathMatch: 'full' },
  {
    path: 'games',
    loadComponent: () =>
      import('./features/games/games-list/games-list.component').then(m => m.GamesListComponent)
  },
  {
    path: 'games/new',
    canActivate: [adminGuard],
    loadComponent: () =>
      import('./features/games/game-form/game-form.component').then(m => m.GameFormComponent)
  },
  {
    path: 'games/:id/edit',
    canActivate: [adminGuard],
    loadComponent: () =>
      import('./features/games/game-form/game-form.component').then(m => m.GameFormComponent)
  },
  {
    path: 'games/:id',
    loadComponent: () =>
      import('./features/games/game-detail/game-detail.component').then(m => m.GameDetailComponent)
  },
  {
    path: 'login',
    loadComponent: () =>
      import('./features/auth/login/login.component').then(m => m.LoginComponent)
  },
  {
    path: 'register',
    loadComponent: () =>
      import('./features/auth/register/register.component').then(m => m.RegisterComponent)
  },
  { path: '**', redirectTo: 'games' }
];
