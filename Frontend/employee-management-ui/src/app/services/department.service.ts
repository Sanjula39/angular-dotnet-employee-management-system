import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { Department, CreateDepartmentDto, UpdateDepartmentDto } from '../models/department.model';
import { Employee } from '../models/employee.model';

@Injectable({
  providedIn: 'root'
})
export class DepartmentService {
  private readonly API_URL = `${environment.apiUrl}/departments`;

  constructor(private http: HttpClient) { }

  getAllDepartments(): Observable<Department[]> {
    return this.http.get<Department[]>(this.API_URL);
  }

  getDepartmentById(id: number): Observable<Department> {
    return this.http.get<Department>(`${this.API_URL}/${id}`);
  }

  createDepartment(department: CreateDepartmentDto): Observable<Department> {
    return this.http.post<Department>(this.API_URL, department);
  }

  updateDepartment(id: number, department: UpdateDepartmentDto): Observable<Department> {
    return this.http.put<Department>(`${this.API_URL}/${id}`, department);
  }

  deleteDepartment(id: number): Observable<void> {
    return this.http.delete<void>(`${this.API_URL}/${id}`);
  }

  getDepartmentEmployees(id: number): Observable<Employee[]> {
    return this.http.get<Employee[]>(`${this.API_URL}/${id}/employees`);
  }
}
