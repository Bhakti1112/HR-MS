
import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import {
  FormBuilder,
  ReactiveFormsModule,
  Validators
} from '@angular/forms';

import { ActivatedRoute, Router } from '@angular/router';

import { DepartmentService } from '../../services/department.services';
import {
  CreateDepartmentRequest,
  UpdateDepartmentRequest
} from '../../models/department.models';

@Component({
  selector: 'app-create-department',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './create-department.html',
  styleUrl: './create-department.scss'
})
export class CreateDepartment implements OnInit {

  private fb = inject(FormBuilder);
  private departmentService = inject(DepartmentService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);

  departmentId: number | null = null;
  isEditMode = false;
  isLoading = false;
  errorMessage = '';

  departmentForm = this.fb.group({
    name: ['', [
      Validators.required,
      Validators.minLength(2),
      Validators.maxLength(100)
    ]],

    code: ['', [
      Validators.required,
      Validators.maxLength(20)
    ]],

    description: ['', [
      Validators.maxLength(500)
    ]]
  });

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');

    if (id) {
      this.departmentId = Number(id);
      this.isEditMode = true;
      this.loadDepartment();
    }
  }

  loadDepartment(): void {
    if (this.departmentId === null) return;

    this.isLoading = true;

    this.departmentService
      .getDepartmentById(this.departmentId)
      .subscribe({
        next: (department) => {
          this.departmentForm.patchValue({
            name: department.name,
            code: department.code,
            description: department.description ?? ''
          });

          this.isLoading = false;
        },
        error: (error) => {
          console.error(error);
          this.errorMessage = 'Unable to load department details.';
          this.isLoading = false;
        }
      });
  }

  onSubmit(): void {
    if (this.departmentForm.invalid) {
      this.departmentForm.markAllAsTouched();
      return;
    }

    const formValue = this.departmentForm.getRawValue();

    const request: CreateDepartmentRequest = {
      name: formValue.name!.trim(),
      code: formValue.code!.trim(),
      description: formValue.description?.trim() ?? ''
    };

    this.isLoading = true;
    this.errorMessage = '';

    if (this.isEditMode && this.departmentId !== null) {

      const updateRequest: UpdateDepartmentRequest = request;

      this.departmentService
        .updateDepartment(this.departmentId, updateRequest)
        .subscribe({
          next: () => this.navigateToList(),
          error: (error) => this.handleError(error)
        });

    } else {

      this.departmentService
        .createDepartment(request)
        .subscribe({
          next: () => this.navigateToList(),
          error: (error) => this.handleError(error)
        });
    }
  }

  handleError(error: any): void {
    console.error(error);
    this.errorMessage =
      error.error?.message || 'Something went wrong. Please try again.';
    this.isLoading = false;
  }

  navigateToList(): void {
    this.router.navigate(['/departments']);
  }
}
