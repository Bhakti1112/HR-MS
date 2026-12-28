
import { Routes } from '@angular/router';

import { DepartmentList } from './components/list-department/list-department';
import { CreateDepartment } from './components/create-department/create-department';

export const DEPARTMENT_ROUTES: Routes = [
  {
    path: '',
    component: DepartmentList
  },
  {
    path: 'create',
    component: CreateDepartment
  },
  {
    path: 'edit/:id',
    component: CreateDepartment
  }
];
