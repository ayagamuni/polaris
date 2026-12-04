import { CommonModule, DatePipe } from '@angular/common';
import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { getApiErrorMessage } from '../../core/api-error';
import { AuthSessionService } from '../../core/auth-session.service';
import { NotificationService } from '../../core/notification.service';
import {
  roleLabels,
  severityLabels,
  statusLabels,
  type ApplicationRole,
  type DashboardSummary,
  type WorkOrderFilters,
  type WorkOrderListItem,
  workOrderSeverities,
  workOrderStatuses,
} from '../../core/models';
import { WorkOrderApiService } from '../../core/work-order-api.service';

@Component({
  selector: 'app-dashboard-page',
  imports: [CommonModule, FormsModule, RouterLink, DatePipe],
  templateUrl: './dashboard-page.component.html',
  styleUrl: './dashboard-page.component.scss',
})
export class DashboardPageComponent implements OnInit {
  protected readonly authSession = inject(AuthSessionService);

  private readonly workOrders = inject(WorkOrderApiService);
  private readonly notifications = inject(NotificationService);
  private readonly router = inject(Router);

  protected readonly roleLabels = roleLabels;
  protected readonly severityLabels = severityLabels;
  protected readonly statusLabels = statusLabels;
  protected readonly statusOptions = workOrderStatuses;
  protected readonly severityOptions = workOrderSeverities;

  protected readonly dashboard = signal<DashboardSummary | null>(null);
  protected readonly listItems = signal<WorkOrderListItem[]>([]);
  protected readonly totalCount = signal(0);
  protected readonly isLoading = signal(true);
  protected readonly isSwitchingRole = signal(false);
  protected readonly errorMessage = signal('');
  protected readonly profile = this.authSession.profile;
  protected readonly activeRole = computed(() => this.dashboard()?.dashboardRole ?? this.authSession.activeRole());
  protected readonly canCreate = computed(() => this.activeRole() === 'Initiator');

  protected readonly filters: WorkOrderFilters = {
    pageNumber: 1,
    pageSize: 25,
    status: '',
    severity: '',
    search: '',
    plant: '',
  };

  public async ngOnInit(): Promise<void> {
    await this.loadAll();
  }

  protected async refresh(): Promise<void> {
    await this.loadAll();
  }

  protected async applyFilters(): Promise<void> {
    this.filters.pageNumber = 1;
    await this.loadList();
  }

  protected async resetFilters(): Promise<void> {
    this.filters.pageNumber = 1;
    this.filters.pageSize = 25;
    this.filters.status = '';
    this.filters.severity = '';
    this.filters.search = '';
    this.filters.plant = '';
    this.filters.overdue = undefined;
    await this.loadList();
  }

  protected async switchRole(role: ApplicationRole): Promise<void> {
    if (role === this.authSession.activeRole()) {
      return;
    }

    this.isSwitchingRole.set(true);
    try {
      await this.authSession.switchRole(role);
      this.notifications.showSuccess('Role switched', `You are now working in the ${roleLabels[role]} dashboard.`);
      await this.loadAll();
    } catch (error) {
      this.notifications.showError('Role switch failed', getApiErrorMessage(error, 'Unable to switch role.'));
    } finally {
      this.isSwitchingRole.set(false);
    }
  }

  protected async logout(): Promise<void> {
    this.authSession.logout();
    await this.router.navigateByUrl('/login');
  }

  private async loadAll(): Promise<void> {
    this.isLoading.set(true);
    this.errorMessage.set('');

    try {
      await Promise.all([this.loadDashboard(), this.loadList()]);
    } catch (error) {
      this.errorMessage.set(getApiErrorMessage(error, 'Unable to load your dashboard.'));
    } finally {
      this.isLoading.set(false);
    }
  }

  private async loadDashboard(): Promise<void> {
    this.dashboard.set(await this.workOrders.getDashboard());
  }

  private async loadList(): Promise<void> {
    const result = await this.workOrders.listWorkOrders(this.filters);
    this.listItems.set(result.items);
    this.totalCount.set(result.totalCount);
  }
}
