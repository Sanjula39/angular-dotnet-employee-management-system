export interface Employee {
  employeeId: number;
  firstName: string;
  lastName: string;
  email: string;
  phone?: string;
  departmentId?: number;
  departmentName?: string;
  roleId: number;
  roleName: string;
  dateOfBirth?: Date;
  hireDate: Date;
  salary: number;
  isActive: boolean;
}

export interface CreateEmployeeDto {
  firstName: string;
  lastName: string;
  email: string;
  phone?: string;
  departmentId?: number;
  roleId: number;
  password: string;
  dateOfBirth?: Date;
  hireDate: Date;
  salary: number;
}

export interface UpdateEmployeeDto {
  employeeId: number;
  firstName: string;
  lastName: string;
  email: string;
  phone?: string;
  departmentId?: number;
  roleId: number;
  dateOfBirth?: Date;
  hireDate: Date;
  salary: number;
  isActive: boolean;
}
