import { CommonModule, DatePipe } from '@angular/common';
import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { FormBuilder, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { getApiErrorMessage } from '../../core/api-error';
import { AuthSessionService } from '../../core/auth-session.service';
import { NotificationService } from '../../core/notification.service';
import {
  MAX_ATTACHMENT_BYTES,
  roleLabels,
  severityLabels,
  sourceLabels,
  statusLabels,
  type AllowedAction,
  type Attachment,
  type CreateWorkOrderRequest,
  type DeleteWorkOrderRequest,
  type UpdateWorkOrderRequest,
  type UserSummary,
  type WorkOrderDetail,
  type WorkOrderSeverity,
  type WorkOrderSource,
  workOrderSeverities,
  workOrderSources,
} from '../../core/models';
import { WorkOrderApiService } from '../../core/work-order-api.service';

@Component({
  selector: 'app-work-order-page',
  imports: [CommonModule, ReactiveFormsModule, FormsModule, DatePipe],
  templateUrl: './work-order-page.component.html',
  styleUrl: './work-order-page.component.scss',
})
export class WorkOrderPageComponent implements OnInit {
  private readonly formBuilder = inject(FormBuilder);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly workOrders = inject(WorkOrderApiService);
  private readonly notifications = inject(NotificationService);
  protected readonly authSession = inject(AuthSessionService);

  protected readonly roleLabels = roleLabels;
  protected readonly severityLabels = severityLabels;
  protected readonly sourceLabels = sourceLabels;
  protected readonly statusLabels = statusLabels;
  protected readonly sourceOptions = workOrderSources;
  protected readonly severityOptions = workOrderSeverities;
  protected readonly maxAttachmentMb = Math.round(MAX_ATTACHMENT_BYTES / (1024 * 1024));

  protected readonly isNew = signal(!this.route.snapshot.paramMap.get('id'));
  protected readonly isLoading = signal(true);
  protected readonly isSaving = signal(false);
  protected readonly isUploadingAttachment = signal(false);
  protected readonly activeAction = signal<string | null>(null);
  protected readonly errorMessage = signal('');
  protected readonly attachmentError = signal('');
  protected readonly actionComment = signal('');
  protected readonly deleteReason = signal('');
  protected readonly workOrder = signal<WorkOrderDetail | null>(null);
  protected readonly ownerOptions = signal<UserSummary[]>([]);
  protected readonly approverOptions = signal<UserSummary[]>([]);
  protected readonly activeRole = this.authSession.activeRole;
  protected readonly activeRoleLabel = computed(() => {
    const role = this.activeRole();
    return role ? roleLabels[role] : 'Not signed in';
  });
  protected readonly pageTitle = computed(() => this.isNew() ? 'Create corrective action request' : this.workOrder()?.number ?? 'Work order');
  protected readonly pageSubtitle = computed(() => this.isNew()
    ? 'Create a new draft, capture the issue clearly, and submit it when the record is ready.'
    : 'Review the live record, update workflow evidence, manage attachments, and keep the audit trail complete.');
  protected readonly availableActions = computed(() => (this.workOrder()?.allowedActions ?? []).filter((action) => action.key !== 'add-attachment'));
  protected readonly canSave = computed(() => this.isNew() || this.availableActions().some((action) => ['edit-draft', 'update', 'reassign'].includes(action.key)));
  protected readonly canUploadAttachments = computed(() => this.workOrder()?.canAddAttachment ?? false);
  protected readonly canSoftDelete = computed(() => this.availableActions().some((action) => action.key === 'soft-delete'));
  protected readonly showOwnerWorkflowFields = computed(() => this.activeRole() === 'Owner');

  protected readonly workOrderForm = this.formBuilder.nonNullable.group({
    title: ['', [Validators.required, Validators.maxLength(200)]],
    description: ['', [Validators.required, Validators.maxLength(4000)]],
    source: ['InternalAudit' as WorkOrderSource, [Validators.required]],
    severity: ['Medium' as WorkOrderSeverity, [Validators.required]],
    plant: ['', [Validators.required, Validators.maxLength(150)]],
    line: ['', [Validators.maxLength(150)]],
    partNumber: ['', [Validators.maxLength(150)]],
    dueDate: [''],
    ownerId: [''],
    approverId: [''],
    containmentAction: ['', [Validators.maxLength(4000)]],
    rootCause: ['', [Validators.maxLength(4000)]],
    correctiveActionPlan: ['', [Validators.maxLength(4000)]],
    verificationNotes: ['', [Validators.maxLength(4000)]],
  });

  public async ngOnInit(): Promise<void> {
    await this.loadPage();
  }

  protected async saveWorkOrder(): Promise<void> {
    if (this.workOrderForm.invalid) {
      this.workOrderForm.markAllAsTouched();
      this.errorMessage.set('Please complete the required work-order fields before saving.');
      return;
    }

    this.isSaving.set(true);
    this.errorMessage.set('');

    try {
      if (this.isNew()) {
        const created = await this.workOrders.createWorkOrder(this.buildCreateRequest());
        this.notifications.showSuccess('Draft created', 'The work order draft was created successfully.');
        await this.applyDetail(created, true);
        await this.router.navigate(['/work-orders', created.id]);
        return;
      }

      await this.saveExistingWorkOrder(true);
    } catch (error) {
      const message = getApiErrorMessage(error, 'Unable to save the work order.');
      this.errorMessage.set(message);
      this.notifications.showError('Save failed', message);
    } finally {
      this.isSaving.set(false);
    }
  }

  protected async handleAction(action: AllowedAction): Promise<void> {
    if (!this.workOrder()) {
      return;
    }

    this.activeAction.set(action.key);
    this.errorMessage.set('');

    try {
      switch (action.key) {
        case 'edit-draft':
        case 'update':
        case 'reassign':
          await this.saveExistingWorkOrder(true);
          return;
        case 'submit':
          await this.persistChangesIfNeeded();
          await this.submitWorkOrder();
          return;
        case 'soft-delete':
          await this.softDeleteWorkOrder();
          return;
        default:
          await this.persistChangesIfNeeded();
          await this.transitionWorkOrder(action.key);
          return;
      }
    } catch (error) {
      const message = getApiErrorMessage(error, 'Unable to perform the requested workflow action.');
      this.errorMessage.set(message);
      this.notifications.showError('Action failed', message);
    } finally {
      this.activeAction.set(null);
    }
  }

  protected async uploadAttachment(event: Event): Promise<void> {
    const current = this.workOrder();
    const input = event.target as HTMLInputElement | null;
    const file = input?.files?.[0] ?? null;

    if (!current || !file || !input) {
      return;
    }

    if (file.size > MAX_ATTACHMENT_BYTES) {
      this.attachmentError.set(`Attachments must be ${this.maxAttachmentMb} MB or smaller.`);
      input.value = '';
      return;
    }

    this.attachmentError.set('');
    this.isUploadingAttachment.set(true);

    try {
      await this.workOrders.uploadAttachment(current.id, file);
      await this.reloadWorkOrder();
      this.notifications.showSuccess('Attachment added', `${file.name} is now linked to this draft.`);
    } catch (error) {
      const message = getApiErrorMessage(error, 'Unable to upload the attachment.');
      this.attachmentError.set(message);
      this.notifications.showError('Upload failed', message);
    } finally {
      input.value = '';
      this.isUploadingAttachment.set(false);
    }
  }

  protected async deleteAttachment(attachment: Attachment): Promise<void> {
    const current = this.workOrder();
    if (!current) {
      return;
    }

    this.activeAction.set(`attachment-${attachment.id}`);
    this.attachmentError.set('');

    try {
      await this.workOrders.deleteAttachment(current.id, attachment.id);
      await this.reloadWorkOrder();
      this.notifications.showSuccess('Attachment removed', `${attachment.fileName} was removed from the draft.`);
    } catch (error) {
      const message = getApiErrorMessage(error, 'Unable to delete the attachment.');
      this.attachmentError.set(message);
      this.notifications.showError('Delete failed', message);
    } finally {
      this.activeAction.set(null);
    }
  }

  protected async downloadAttachment(attachment: Attachment): Promise<void> {
    const current = this.workOrder();
    if (!current) {
      return;
    }

    try {
      await this.workOrders.downloadAttachment(current.id, attachment.id, attachment.fileName);
    } catch (error) {
      const message = getApiErrorMessage(error, 'Unable to download the attachment.');
      this.notifications.showError('Download failed', message);
    }
  }

  protected async returnToDashboard(): Promise<void> {
    await this.router.navigateByUrl('/dashboard');
  }

  protected requiresActionComment(actionKey: string): boolean {
    return actionKey === 'send-back' || actionKey === 'cancel';
  }

  private async loadPage(): Promise<void> {
    this.isLoading.set(true);
    this.errorMessage.set('');

    try {
      if (this.isNew()) {
        this.isLoading.set(false);
        return;
      }

      const workOrderId = this.route.snapshot.paramMap.get('id');
      if (!workOrderId) {
        throw new Error('Work order identifier is missing.');
      }

      const [detail, ownerUsers, approverUsers] = await Promise.all([
        this.workOrders.getWorkOrder(workOrderId),
        this.workOrders.getAssignableUsers('Owner'),
        this.workOrders.getAssignableUsers('Approver'),
      ]);

      this.ownerOptions.set(ownerUsers);
      this.approverOptions.set(approverUsers);
      await this.applyDetail(detail, false);
    } catch (error) {
      this.errorMessage.set(getApiErrorMessage(error, 'Unable to load the work order.'));
    } finally {
      this.isLoading.set(false);
    }
  }

  private async applyDetail(detail: WorkOrderDetail, loadAssignableUsers: boolean): Promise<void> {
    this.workOrder.set(detail);
    this.isNew.set(false);
    this.actionComment.set('');
    this.deleteReason.set('');
    this.attachmentError.set('');
    this.patchForm(detail);

    if (loadAssignableUsers) {
      const [ownerUsers, approverUsers] = await Promise.all([
        this.workOrders.getAssignableUsers('Owner'),
        this.workOrders.getAssignableUsers('Approver'),
      ]);

      this.ownerOptions.set(ownerUsers);
      this.approverOptions.set(approverUsers);
    }
  }

  private patchForm(detail: WorkOrderDetail): void {
    this.workOrderForm.patchValue({
      title: detail.title,
      description: detail.description,
      source: detail.source,
      severity: detail.severity,
      plant: detail.plant,
      line: detail.line ?? '',
      partNumber: detail.partNumber ?? '',
      dueDate: this.toDateInput(detail.dueDate),
      ownerId: detail.owner?.id ?? '',
      approverId: detail.approver?.id ?? '',
      containmentAction: detail.containmentAction ?? '',
      rootCause: detail.rootCause ?? '',
      correctiveActionPlan: detail.correctiveActionPlan ?? '',
      verificationNotes: detail.verificationNotes ?? '',
    });
    this.workOrderForm.markAsPristine();
  }

  private buildCreateRequest(): CreateWorkOrderRequest {
    const value = this.workOrderForm.getRawValue();

    return {
      title: value.title.trim(),
      description: value.description.trim(),
      source: value.source,
      severity: value.severity,
      plant: value.plant.trim(),
      line: this.asNullable(value.line),
      partNumber: this.asNullable(value.partNumber),
    };
  }

  private buildUpdateRequest(concurrencyToken: string): UpdateWorkOrderRequest {
    const value = this.workOrderForm.getRawValue();

    return {
      title: value.title.trim(),
      description: value.description.trim(),
      source: value.source,
      severity: value.severity,
      plant: value.plant.trim(),
      line: this.asNullable(value.line),
      partNumber: this.asNullable(value.partNumber),
      dueDate: this.asNullableDate(value.dueDate),
      ownerId: this.asNullable(value.ownerId),
      approverId: this.asNullable(value.approverId),
      containmentAction: this.asNullable(value.containmentAction),
      rootCause: this.asNullable(value.rootCause),
      correctiveActionPlan: this.asNullable(value.correctiveActionPlan),
      verificationNotes: this.asNullable(value.verificationNotes),
      concurrencyToken,
    };
  }

  private async saveExistingWorkOrder(showToast: boolean): Promise<void> {
    const current = this.requireWorkOrder();
    const updated = await this.workOrders.updateWorkOrder(current.id, this.buildUpdateRequest(current.concurrencyToken));
    await this.applyDetail(updated, false);

    if (showToast) {
      this.notifications.showSuccess('Work order saved', 'The latest work-order changes were stored successfully.');
    }
  }

  private async persistChangesIfNeeded(): Promise<void> {
    if (!this.workOrder() || !this.workOrderForm.dirty) {
      return;
    }

    await this.saveExistingWorkOrder(false);
  }

  private async submitWorkOrder(): Promise<void> {
    const current = this.requireWorkOrder();
    const submitted = await this.workOrders.submitWorkOrder(current.id, current.concurrencyToken);
    await this.applyDetail(submitted, false);
    this.notifications.showSuccess('Work order submitted', 'The draft is now open and owner and approver assignments have been applied.');
  }

  private async transitionWorkOrder(actionKey: string): Promise<void> {
    if (this.requiresActionComment(actionKey) && !this.actionComment().trim()) {
      this.errorMessage.set('A workflow comment is required for this action.');
      return;
    }

    if (actionKey === 'close' && !this.asNullable(this.workOrderForm.controls.verificationNotes.value)) {
      this.errorMessage.set('Verification notes are required before closing the work order.');
      return;
    }

    const current = this.requireWorkOrder();
    const updated = await this.workOrders.moveByAction(current.id, actionKey, current.concurrencyToken, this.actionComment());
    await this.applyDetail(updated, false);
    this.notifications.showSuccess('Workflow updated', `The work order is now in ${statusLabels[updated.status]}.`);
  }

  private async softDeleteWorkOrder(): Promise<void> {
    const reason = this.deleteReason().trim();
    if (!reason) {
      this.errorMessage.set('Enter a delete reason to soft delete the work order.');
      return;
    }

    const current = this.requireWorkOrder();
    const request: DeleteWorkOrderRequest = {
      reason,
      concurrencyToken: current.concurrencyToken,
    };

    await this.workOrders.deleteWorkOrder(current.id, request);
    this.notifications.showSuccess('Work order deleted', 'The work order was soft deleted and retained for audit history.');
    await this.router.navigateByUrl('/dashboard');
  }

  private async reloadWorkOrder(): Promise<void> {
    const current = this.requireWorkOrder();
    const detail = await this.workOrders.getWorkOrder(current.id);
    await this.applyDetail(detail, false);
  }

  private requireWorkOrder(): WorkOrderDetail {
    const current = this.workOrder();
    if (!current) {
      throw new Error('Work order is not loaded.');
    }

    return current;
  }

  private asNullable(value: string): string | null {
    const trimmed = value.trim();
    return trimmed.length > 0 ? trimmed : null;
  }

  private asNullableDate(value: string): string | null {
    return value.trim().length > 0 ? value : null;
  }

  private toDateInput(value: string | null): string {
    return value ? value.slice(0, 10) : '';
  }
}
