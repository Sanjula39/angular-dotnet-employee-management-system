import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import {
  DashboardStats,
  EmployeesByDepartment,
  EmployeesByRole,
  SalaryDistribution,
  RecentHire,
  MonthlyHiringTrend
} from '../models/dashboard.model';

@Injectable({
  providedIn: 'root'
})
export class DashboardService {
  private readonly API_URL = `${environment.apiUrl}/dashboard`;

  constructor(private http: HttpClient) { }

  getDashboardStats(): Observable<DashboardStats> {
    return this.http.get<DashboardStats>(`${this.API_URL}/stats`);
  }

  getEmployeesByDepartment(): Observable<EmployeesByDepartment[]> {
    return this.http.get<EmployeesByDepartment[]>(`${this.API_URL}/employees-by-department`);
  }

  getEmployeesByRole(): Observable<EmployeesByRole[]> {
    return this.http.get<EmployeesByRole[]>(`${this.API_URL}/employees-by-role`);
  }

  getSalaryDistribution(): Observable<SalaryDistribution[]> {
    return this.http.get<SalaryDistribution[]>(`${this.API_URL}/salary-distribution`);
  }

  getRecentHires(count: number = 5): Observable<RecentHire[]> {
    return this.http.get<RecentHire[]>(`${this.API_URL}/recent-hires?count=${count}`);
  }

  getMonthlyHiringTrend(): Observable<MonthlyHiringTrend[]> {
    return this.http.get<MonthlyHiringTrend[]>(`${this.API_URL}/monthly-hiring-trend`);
  }
}
