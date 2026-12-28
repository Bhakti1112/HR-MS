
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { environment } from '../../../../environment/environment';

import {
  Department,
  CreateDepartmentRequest,
  UpdateDepartmentRequest
} from '../models/department.models';

@Injectable({
  providedIn: 'root'
})
export class DepartmentService {

  private http = inject(HttpClient);

  private apiUrl = `${environment.apiUrl}/departments`;

  // Get all departments
  getAllDepartments(): Observable<Department[]> {
    return this.http.get<Department[]>(this.apiUrl);
  }

  // Get department by ID
  getDepartmentById(id: number): Observable<Department> {
    return this.http.get<Department>(`${this.apiUrl}/${id}`);
  }

  // Create department
  createDepartment(
    request: CreateDepartmentRequest
  ): Observable<Department> {
    return this.http.post<Department>(this.apiUrl, request);
  }

  // Update department
  updateDepartment(
    id: number,
    request: UpdateDepartmentRequest
  ): Observable<Department> {
    return this.http.put<Department>(
      `${this.apiUrl}/${id}`,
      request
    );
  }

  // Delete / Deactivate department
  deleteDepartment(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}
