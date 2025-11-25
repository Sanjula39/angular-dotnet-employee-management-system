export interface DashboardStats {
  totalEmployees: number;
  totalDepartments: number;
  averageSalary: number;
  newHiresThisMonth: number;
}

export interface EmployeesByDepartment {
  departmentName: string;
  employeeCount: number;
}

export interface EmployeesByRole {
  roleName: string;
  employeeCount: number;
}

export interface SalaryDistribution {
  salaryRange: string;
  employeeCount: number;
}

export interface RecentHire {
  employeeId: number;
  fullName: string;
  email: string;
  departmentName?: string;
  roleName: string;
  hireDate: Date;
}

export interface MonthlyHiringTrend {
  month: string;
  hireCount: number;
}
