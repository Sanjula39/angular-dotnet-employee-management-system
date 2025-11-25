import { Component, Inject, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { MatSnackBar } from '@angular/material/snack-bar';
import { EmployeeService } from '../../services/employee.service';
import { DepartmentService } from '../../services/department.service';
import { Employee, CreateEmployeeDto, UpdateEmployeeDto } from '../../models/employee.model';
import { Department } from '../../models/department.model';

@Component({
  selector: 'app-employee-form',
  templateUrl: './employee-form.component.html',
  styleUrls: ['./employee-form.component.scss']
})
export class EmployeeFormComponent implements OnInit {
  employeeForm!: FormGroup;
  isEditMode = false;
  loading = false;
  departments: Department[] = [];
  roles = [
    { id: 1, name: 'Admin' },
    { id: 2, name: 'Manager' },
    { id: 3, name: 'Employee' }
  ];

  constructor(
    private formBuilder: FormBuilder,
    private employeeService: EmployeeService,
    private departmentService: DepartmentService,
    private snackBar: MatSnackBar,
    public dialogRef: MatDialogRef<EmployeeFormComponent>,
    @Inject(MAT_DIALOG_DATA) public data: Employee | null
  ) {}

  ngOnInit(): void {
    this.isEditMode = !!this.data;
    this.loadDepartments();
    this.initializeForm();
  }

  loadDepartments(): void {
    this.departmentService.getAllDepartments().subscribe({
      next: (data) => {
        this.departments = data.filter(d => d.isActive);
      },
      error: (error) => {
        this.showError('Failed to load departments');
      }
    });
  }

  initializeForm(): void {
    this.employeeForm = this.formBuilder.group({
      firstName: [this.data?.firstName || '', Validators.required],
      lastName: [this.data?.lastName || '', Validators.required],
      email: [this.data?.email || '', [Validators.required, Validators.email]],
      phone: [this.data?.phone || ''],
      departmentId: [this.data?.departmentId || null],
      roleId: [this.data?.roleId || 3, Validators.required],
      password: [this.isEditMode ? null : '', this.isEditMode ? [] : [Validators.required, Validators.minLength(6)]],
      dateOfBirth: [this.data?.dateOfBirth || null],
      hireDate: [this.data?.hireDate || new Date(), Validators.required],
      salary: [this.data?.salary || 0, [Validators.required, Validators.min(0)]],
      isActive: [this.data?.isActive ?? true]
    });
  }

  onSubmit(): void {
    if (this.employeeForm.invalid) {
      return;
    }

    this.loading = true;

    if (this.isEditMode && this.data) {
      const updateDto: UpdateEmployeeDto = {
        employeeId: this.data.employeeId,
        ...this.employeeForm.value
      };
      
      this.employeeService.updateEmployee(this.data.employeeId, updateDto).subscribe({
        next: () => {
          this.showSuccess('Employee updated successfully');
          this.dialogRef.close(true);
        },
        error: (error) => {
          this.showError(error.error?.message || 'Failed to update employee');
          this.loading = false;
        }
      });
    } else {
      const createDto: CreateEmployeeDto = this.employeeForm.value;
      
      this.employeeService.createEmployee(createDto).subscribe({
        next: () => {
          this.showSuccess('Employee created successfully');
          this.dialogRef.close(true);
        },
        error: (error) => {
          this.showError(error.error?.message || 'Failed to create employee');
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
