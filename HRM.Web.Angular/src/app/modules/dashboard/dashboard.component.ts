import { Component, OnInit } from '@angular/core';
import { EmployeeService } from './services/employee.service';
import { Employee } from './models/employee.model';

/**
 * Main dashboard component showing key HR metrics and statistics
 */
@Component({
  selector: 'app-dashboard',
  templateUrl: './dashboard.component.html',
  styleUrls: ['./dashboard.component.scss']
})
export class DashboardComponent implements OnInit {
  // Statistics
  totalEmployees = 0;
  activeEmployees = 0;
  onLeaveToday = 0;
  pendingApprovals = 0;

  // Chart data
  departmentChartData: any;
  attendanceChartData: any;
  leaveChartData: any;

  // Recent activities
  recentActivities: any[] = [];

  loading = true;

  constructor(private employeeService: EmployeeService) {}

  ngOnInit(): void {
    this.loadDashboardData();
  }

  /**
   * Loads all dashboard data
   */
  private loadDashboardData(): void {
    this.loading = true;

    // Load employee statistics
    this.employeeService.getEmployeeStats().subscribe(
      (stats: any) => {
        this.totalEmployees = stats.total;
        this.activeEmployees = stats.active;
        this.onLeaveToday = stats.onLeave;
        this.pendingApprovals = stats.pendingApprovals;

        // Prepare chart data
        this.prepareDepartmentChart(stats.byDepartment);
        this.prepareAttendanceChart(stats.attendanceTrend);
        this.prepareLeaveChart(stats.leaveStats);

        this.loading = false;
      },
      (error: any) => {
        console.error('Error loading dashboard data:', error);
        this.loading = false;
      }
    );
  }

  /**
   * Prepares department distribution chart
   */
  private prepareDepartmentChart(data: any[]): void {
    this.departmentChartData = {
      labels: data.map((d: any) => d.name),
      datasets: [
        {
          data: data.map((d: any) => d.count),
          backgroundColor: [
            '#FF6384',
            '#36A2EB',
            '#FFCE56',
            '#4BC0C0',
            '#9966FF',
            '#FF9F40'
          ]
        }
      ]
    };
  }

  /**
   * Prepares attendance trend chart
   */
  private prepareAttendanceChart(data: any[]): void {
    this.attendanceChartData = {
      labels: data.map((d: any) => d.date),
      datasets: [
        {
          label: 'Present',
          data: data.map((d: any) => d.present),
          borderColor: '#4CAF50',
          fill: false
        },
        {
          label: 'Absent',
          data: data.map((d: any) => d.absent),
          borderColor: '#F44336',
          fill: false
        },
        {
          label: 'Late',
          data: data.map((d: any) => d.late),
          borderColor: '#FF9800',
          fill: false
        }
      ]
    };
  }

  /**
   * Prepares leave statistics chart
   */
  private prepareLeaveChart(data: any): void {
    this.leaveChartData = {
      labels: ['Approved', 'Pending', 'Rejected'],
      datasets: [
        {
          data: [data.approved, data.pending, data.rejected],
          backgroundColor: ['#4CAF50', '#FF9800', '#F44336']
        }
      ]
    };
  }

  /**
   * Refreshes dashboard data
   */
  refreshDashboard(): void {
    this.loadDashboardData();
  }
}
