
import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { DepartmentService } from '../../services/department.services';
import { Department } from '../../models/department.models';

@Component({
  selector: 'app-department-list',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './list-department.html',
  styleUrl: './list-department.scss'
})
export class DepartmentList implements OnInit {

  private departmentService = inject(DepartmentService);
  private router = inject(Router);

  departments: Department[] = [];
  filteredDepartments: Department[] = [];

  searchText = '';
  isLoading = false;
  errorMessage = '';

  ngOnInit(): void {
    this.loadDepartments();
  }

  loadDepartments(): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.departmentService.getAllDepartments().subscribe({
      next: (response) => {
        this.departments = response;
        this.filteredDepartments = response;
        this.isLoading = false;
      },
      error: (error) => {
        console.error(error);
        this.errorMessage = 'Unable to load departments.';
        this.isLoading = false;
      }
    });
  }

  searchDepartments(): void {
    const search = this.searchText.toLowerCase().trim();

    this.filteredDepartments = this.departments.filter(department =>
      department.name.toLowerCase().includes(search) ||
      department.code.toLowerCase().includes(search)
    );
  }

  createDepartment(): void {
    this.router.navigate(['/departments/create']);
  }

  editDepartment(id: number): void {
    this.router.navigate(['/departments/edit', id]);
  }

  deactivateDepartment(id: number): void {
    const confirmed = confirm(
      'Are you sure you want to deactivate this department?'
    );

    if (!confirmed) return;

    this.departmentService.deleteDepartment(id).subscribe({
      next: () => {
        this.loadDepartments();
      },
      error: (error) => {
        console.error(error);
        this.errorMessage = 'Unable to deactivate department.';
      }
    });
  }
}
