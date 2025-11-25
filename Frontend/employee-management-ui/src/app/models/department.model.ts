export interface Department {
  departmentId: number;
  departmentName: string;
  description?: string;
  managerId?: number;
  managerName?: string;
  isActive: boolean;
  employeeCount: number;
}

export interface CreateDepartmentDto {
  departmentName: string;
  description?: string;
  managerId?: number;
}

export interface UpdateDepartmentDto {
  departmentId: number;
  departmentName: string;
  description?: string;
  managerId?: number;
  isActive: boolean;
}
