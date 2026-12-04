import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import {
  API_BASE_URL,
  type ApplicationRole,
  type Attachment,
  type CreateWorkOrderRequest,
  type DashboardSummary,
  type DeleteWorkOrderRequest,
  type PagedResult,
  type UpdateWorkOrderRequest,
  type UserSummary,
  type WorkOrderDetail,
  type WorkOrderFilters,
  type WorkOrderListItem,
  type WorkOrderStatus,
  type TransitionWorkOrderRequest,
} from './models';

@Injectable({ providedIn: 'root' })
export class WorkOrderApiService {
  private readonly http = inject(HttpClient);

  public getDashboard(): Promise<DashboardSummary> {
    return firstValueFrom(this.http.get<DashboardSummary>(`${API_BASE_URL}/work-orders/dashboard`));
  }

  public listWorkOrders(filters: WorkOrderFilters): Promise<PagedResult<WorkOrderListItem>> {
    let params = new HttpParams();
    Object.entries(filters).forEach(([key, value]) => {
      if (value === undefined || value === null || value === '') {
        return;
      }

      params = params.set(key, String(value));
    });

    return firstValueFrom(this.http.get<PagedResult<WorkOrderListItem>>(`${API_BASE_URL}/work-orders`, { params }));
  }

  public getWorkOrder(id: string): Promise<WorkOrderDetail> {
    return firstValueFrom(this.http.get<WorkOrderDetail>(`${API_BASE_URL}/work-orders/${id}`));
  }

  public createWorkOrder(request: CreateWorkOrderRequest): Promise<WorkOrderDetail> {
    return firstValueFrom(this.http.post<WorkOrderDetail>(`${API_BASE_URL}/work-orders`, request));
  }

  public updateWorkOrder(id: string, request: UpdateWorkOrderRequest): Promise<WorkOrderDetail> {
    return firstValueFrom(this.http.put<WorkOrderDetail>(`${API_BASE_URL}/work-orders/${id}`, request));
  }

  public submitWorkOrder(id: string, concurrencyToken: string): Promise<WorkOrderDetail> {
    return firstValueFrom(this.http.post<WorkOrderDetail>(`${API_BASE_URL}/work-orders/${id}/submit`, { concurrencyToken }));
  }

  public transitionWorkOrder(id: string, request: TransitionWorkOrderRequest): Promise<WorkOrderDetail> {
    return firstValueFrom(this.http.post<WorkOrderDetail>(`${API_BASE_URL}/work-orders/${id}/transition`, request));
  }

  public deleteWorkOrder(id: string, request: DeleteWorkOrderRequest): Promise<void> {
    return firstValueFrom(this.http.delete<void>(`${API_BASE_URL}/work-orders/${id}`, { body: request }));
  }

  public getAssignableUsers(role: ApplicationRole): Promise<UserSummary[]> {
    return firstValueFrom(this.http.get<UserSummary[]>(`${API_BASE_URL}/work-orders/assignable-users`, {
      params: new HttpParams().set('role', role),
    }));
  }

  public uploadAttachment(id: string, file: File): Promise<Attachment> {
    const formData = new FormData();
    formData.append('file', file, file.name);
    return firstValueFrom(this.http.post<Attachment>(`${API_BASE_URL}/work-orders/${id}/attachments`, formData));
  }

  public deleteAttachment(id: string, attachmentId: string): Promise<void> {
    return firstValueFrom(this.http.delete<void>(`${API_BASE_URL}/work-orders/${id}/attachments/${attachmentId}`));
  }

  public downloadAttachment(id: string, attachmentId: string, fileName: string): Promise<void> {
    return firstValueFrom(this.http.get(`${API_BASE_URL}/work-orders/${id}/attachments/${attachmentId}`, {
      observe: 'response',
      responseType: 'blob',
    })).then((response) => {
      const blob = response.body;
      if (!blob) {
        return;
      }

      const url = window.URL.createObjectURL(blob);
      const link = document.createElement('a');
      link.href = url;
      link.download = fileName;
      link.click();
      window.URL.revokeObjectURL(url);
    });
  }

  public moveByAction(id: string, actionKey: string, concurrencyToken: string, comment?: string): Promise<WorkOrderDetail> {
    const targetStatus = this.mapActionToStatus(actionKey);
    return this.transitionWorkOrder(id, { targetStatus, comment: comment?.trim() ? comment : null, concurrencyToken });
  }

  private mapActionToStatus(actionKey: string): WorkOrderStatus {
    switch (actionKey) {
      case 'begin-containment':
        return 'Containment';
      case 'begin-root-cause':
        return 'RootCauseAnalysis';
      case 'begin-corrective-action':
        return 'CorrectiveAction';
      case 'begin-verification':
        return 'Verification';
      case 'close':
        return 'Closed';
      case 'send-back':
        return 'CorrectiveAction';
      case 'cancel':
        return 'Cancelled';
      default:
        throw new Error(`Unsupported workflow action: ${actionKey}`);
    }
  }
}
