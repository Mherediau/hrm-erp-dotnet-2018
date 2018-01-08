import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';
import { environment } from '../../../environments/environment';
import { Employee, EmployeeListResponse, EmployeeSearchParams } from '../models/employee.model';

/**
 * Service for managing employee-related operations
 */
@Injectable({
  providedIn: 'root'
})
export class EmployeeService {
  private apiUrl = `${environment.apiUrl}/employees`;

  constructor(private http: HttpClient) {}

  /**
   * Gets all employees with optional pagination and filtering
   */
  getEmployees(params?: EmployeeSearchParams): Observable<EmployeeListResponse> {
    let httpParams = new HttpParams();

    if (params) {
      if (params.pageNumber) {
        httpParams = httpParams.set('pageNumber', params.pageNumber.toString());
      }
      if (params.pageSize) {
        httpParams = httpParams.set('pageSize', params.pageSize.toString());
      }
      if (params.searchTerm) {
        httpParams = httpParams.set('searchTerm', params.searchTerm);
      }
      if (params.departmentId) {
        httpParams = httpParams.set('departmentId', params.departmentId.toString());
      }
      if (params.status) {
        httpParams = httpParams.set('status', params.status);
      }
      if (params.sortBy) {
        httpParams = httpParams.set('sortBy', params.sortBy);
      }
      if (params.sortOrder) {
        httpParams = httpParams.set('sortOrder', params.sortOrder);
      }
    }

    return this.http.get<EmployeeListResponse>(this.apiUrl, { params: httpParams });
  }

  /**
   * Gets a single employee by ID
   */
  getEmployeeById(id: number): Observable<Employee> {
    return this.http.get<Employee>(`${this.apiUrl}/${id}`);
  }

  /**
   * Creates a new employee
   */
  createEmployee(employee: Employee): Observable<Employee> {
    return this.http.post<Employee>(this.apiUrl, employee);
  }

  /**
   * Updates an existing employee
   */
  updateEmployee(id: number, employee: Employee): Observable<Employee> {
    return this.http.put<Employee>(`${this.apiUrl}/${id}`, employee);
  }

  /**
   * Deletes an employee (soft delete)
   */
  deleteEmployee(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }

  /**
   * Gets employee statistics
   */
  getEmployeeStats(): Observable<any> {
    return this.http.get<any>(`${this.apiUrl}/statistics`);
  }

  /**
   * Uploads employee photo
   */
  uploadPhoto(employeeId: number, photo: File): Observable<string> {
    const formData = new FormData();
    formData.append('photo', photo, photo.name);

    return this.http
      .post<{ photoUrl: string }>(`${this.apiUrl}/${employeeId}/photo`, formData)
      .pipe(map(response => response.photoUrl));
  }

  /**
   * Gets employee hierarchy (organization chart)
   */
  getEmployeeHierarchy(): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}/hierarchy`);
  }

  /**
   * Gets employees by department
   */
  getEmployeesByDepartment(departmentId: number): Observable<Employee[]> {
    return this.http.get<Employee[]>(`${this.apiUrl}/department/${departmentId}`);
  }

  /**
   * Gets direct reports for a manager
   */
  getDirectReports(managerId: number): Observable<Employee[]> {
    return this.http.get<Employee[]>(`${this.apiUrl}/${managerId}/direct-reports`);
  }

  /**
   * Exports employees to Excel
   */
  exportToExcel(params?: EmployeeSearchParams): Observable<Blob> {
    let httpParams = new HttpParams();

    if (params) {
      if (params.searchTerm) {
        httpParams = httpParams.set('searchTerm', params.searchTerm);
      }
      if (params.departmentId) {
        httpParams = httpParams.set('departmentId', params.departmentId.toString());
      }
      if (params.status) {
        httpParams = httpParams.set('status', params.status);
      }
    }

    return this.http.get(`${this.apiUrl}/export/excel`, {
      params: httpParams,
      responseType: 'blob'
    });
  }

  /**
   * Imports employees from Excel
   */
  importFromExcel(file: File): Observable<{ successCount: number; errorCount: number; errors: string[] }> {
    const formData = new FormData();
    formData.append('file', file, file.name);

    return this.http.post<{ successCount: number; errorCount: number; errors: string[] }>(
      `${this.apiUrl}/import/excel`,
      formData
    );
  }
}
