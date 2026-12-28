import { Routes } from '@angular/router';

export const routes: Routes = [
  {
    path: 'departments',
    loadChildren: () =>
      import('./features/department/department.routes')
        .then(m => m.DEPARTMENT_ROUTES)
  },
  {
    path: '',
    redirectTo: 'departments',
    pathMatch: 'full'
  },
  {
    path: '**',
    redirectTo: 'departments'
  }
];
