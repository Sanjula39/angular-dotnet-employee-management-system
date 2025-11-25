export interface LoginRequest {
  email: string;
  password: string;
}

export interface LoginResponse {
  token: string;
  refreshToken: string;
  user: User;
}

export interface User {
  employeeId: number;
  firstName: string;
  lastName: string;
  email: string;
  role: string;
  departmentName?: string;
}
