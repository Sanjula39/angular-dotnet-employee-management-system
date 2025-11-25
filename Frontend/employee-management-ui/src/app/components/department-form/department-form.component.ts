import { Component, Inject, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { MatSnackBar } from '@angular/material/snack-bar';
import { DepartmentService } from '../../services/department.service';
import { EmployeeService } from '../../services/employee.service';
import { Department, CreateDepartmentDto, UpdateDepartmentDto } from '../../models/department.model';
import { Employee } from '../../models/employee.model';

@Component({
  selector: 'app-department-form',
  templateUrl: './department-form.component.html',
  styleUrls: ['./department-form.component.scss']
})
export class DepartmentFormComponent implements OnInit {
  departmentForm!: FormGroup;
  isEditMode = false;
  loading = false;
  employees: Employee[] = [];

  constructor(
    private formBuilder: FormBuilder,
    private departmentService: DepartmentService,
    private employeeService: EmployeeService,
    private snackBar: MatSnackBar,
    public dialogRef: MatDialogRef<DepartmentFormComponent>,
    @Inject(MAT_DIALOG_DATA) public data: Department | null
  ) {}

  ngOnInit(): void {
    this.isEditMode = !!this.data;
    this.loadEmployees();
    this.initializeForm();
  }

  loadEmployees(): void {
    this.employeeService.getAllEmployees().subscribe({
      next: (data) => {
        this.employees = data.filter(e => e.isActive);
      },
      error: (error) => {
        this.showError('Failed to load employees');
      }
    });
  }

  initializeForm(): void {
    this.departmentForm = this.formBuilder.group({
      departmentName: [this.data?.departmentName || '', Validators.required],
      description: [this.data?.description || ''],
      managerId: [this.data?.managerId || null],
      isActive: [this.data?.isActive ?? true]
    });
  }

  onSubmit(): void {
    if (this.departmentForm.invalid) {
      return;
    }

    this.loading = true;

    if (this.isEditMode && this.data) {
      const updateDto: UpdateDepartmentDto = {
        departmentId: this.data.departmentId,
        ...this.departmentForm.value
      };
      
      this.departmentService.updateDepartment(this.data.departmentId, updateDto).subscribe({
        next: () => {
          this.showSuccess('Department updated successfully');
          this.dialogRef.close(true);
        },
        error: (error) => {
          this.showError(error.error?.message || 'Failed to update department');
          this.loading = false;
        }
      });
    } else {
      const createDto: CreateDepartmentDto = this.departmentForm.value;
      
      this.departmentService.createDepartment(createDto).subscribe({
        next: () => {
          this.showSuccess('Department created successfully');
          this.dialogRef.close(true);
        },
        error: (error) => {
          this.showError(error.error?.message || 'Failed to create department');
          this.loading = false;
        }
      });
    }
  }

  onCancel(): void {
    this.dialogRef.close(false);
  }

  private showSuccess(message: string): void {
    this.snackBar.open(message, 'Close', { duration: 3000 });
  }

  private showError(message: string): void {
    this.snackBar.open(message, 'Close', { duration: 3000, panelClass: ['error-snackbar'] });
  }
}
