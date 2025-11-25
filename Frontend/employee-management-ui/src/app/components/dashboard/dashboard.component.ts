import { Component, OnInit } from '@angular/core';
import { DashboardService } from '../../services/dashboard.service';
import { DashboardStats, EmployeesByDepartment, EmployeesByRole, SalaryDistribution, RecentHire } from '../../models/dashboard.model';
import { ChartConfiguration } from 'chart.js';

@Component({
  selector: 'app-dashboard',
  templateUrl: './dashboard.component.html',
  styleUrls: ['./dashboard.component.scss']
})
export class DashboardComponent implements OnInit {
  stats: DashboardStats | null = null;
  recentHires: RecentHire[] = [];
  loading = false;

  // Chart configurations
  public deptChartData: ChartConfiguration<'pie'>['data'] = { labels: [], datasets: [] };
  public roleChartData: ChartConfiguration<'doughnut'>['data'] = { labels: [], datasets: [] };
  public salaryChartData: ChartConfiguration<'bar'>['data'] = { labels: [], datasets: [] };

  public pieChartOptions: ChartConfiguration<'pie'>['options'] = {
    responsive: true,
    plugins: {
      legend: { position: 'right' }
    }
  };

  public doughnutChartOptions: ChartConfiguration<'doughnut'>['options'] = {
    responsive: true,
    plugins: {
      legend: { position: 'right' }
    }
  };

  public barChartOptions: ChartConfiguration<'bar'>['options'] = {
    responsive: true,
    plugins: {
      legend: { display: false }
    },
    scales: {
      y: { beginAtZero: true }
    }
  };

  constructor(private dashboardService: DashboardService) {}

  ngOnInit(): void {
    this.loadDashboardData();
  }

  loadDashboardData(): void {
    this.loading = true;

    this.dashboardService.getDashboardStats().subscribe({
      next: (data) => {
        this.stats = data;
      },
      error: (error) => console.error('Failed to load stats', error)
    });

    this.dashboardService.getEmployeesByDepartment().subscribe({
      next: (data) => {
        this.deptChartData = {
          labels: data.map(d => d.departmentName),
          datasets: [{
            data: data.map(d => d.employeeCount),
            backgroundColor: ['#FF6384', '#36A2EB', '#FFCE56', '#4BC0C0', '#9966FF']
          }]
        };
      },
      error: (error) => console.error('Failed to load department data', error)
    });

    this.dashboardService.getEmployeesByRole().subscribe({
      next: (data) => {
        this.roleChartData = {
          labels: data.map(d => d.roleName),
          datasets: [{
            data: data.map(d => d.employeeCount),
            backgroundColor: ['#FF6384', '#36A2EB', '#FFCE56']
          }]
        };
      },
      error: (error) => console.error('Failed to load role data', error)
    });

    this.dashboardService.getSalaryDistribution().subscribe({
      next: (data) => {
        this.salaryChartData = {
          labels: data.map(d => d.salaryRange),
          datasets: [{
            label: 'Employees',
            data: data.map(d => d.employeeCount),
            backgroundColor: '#36A2EB'
          }]
        };
      },
      error: (error) => console.error('Failed to load salary data', error)
    });

    this.dashboardService.getRecentHires(5).subscribe({
      next: (data) => {
        this.recentHires = data;
        this.loading = false;
      },
      error: (error) => {
        console.error('Failed to load recent hires', error);
        this.loading = false;
      }
    });
  }
}
