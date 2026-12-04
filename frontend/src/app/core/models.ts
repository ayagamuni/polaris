export const API_BASE_URL = 'https://localhost:7183/api';
export const MAX_ATTACHMENT_BYTES = 25 * 1024 * 1024;

export type ApplicationRole = 'Initiator' | 'Owner' | 'Approver';
export type WorkOrderStatus =
  | 'Draft'
  | 'Open'
  | 'Containment'
  | 'RootCauseAnalysis'
  | 'CorrectiveAction'
  | 'Verification'
  | 'Closed'
  | 'Cancelled';
export type WorkOrderSeverity = 'Low' | 'Medium' | 'High' | 'Critical';
export type WorkOrderSource = 'InternalAudit' | 'CustomerComplaint' | 'ProductionNonconformance' | 'Supplier';

export interface LoginRequest {
  userName: string;
  password: string;
}

export interface LoginResponse {
  accessToken: string;
  expiresAtUtc: string;
  userId: string;
  displayName: string;
  activeRole: ApplicationRole;
  availableContexts: ApplicationRole[];
}

export interface CurrentUserResponse {
  userId: string;
  userName: string;
  displayName: string;
  email: string;
  activeRole: ApplicationRole;
  assignedRoles: ApplicationRole[];
  availableContexts: ApplicationRole[];
}

export interface SwitchRoleRequest {
  requestedRole: ApplicationRole;
}

export interface UserSummary {
  id: string;
  displayName: string;
  email: string;
}

export interface StatusCount {
  status: WorkOrderStatus;
  count: number;
}

export interface SeverityCount {
  severity: WorkOrderSeverity;
  count: number;
}

export interface WorkOrderListItem {
  id: string;
  number: string;
  title: string;
  status: WorkOrderStatus;
  severity: WorkOrderSeverity;
  plant: string;
  dueDate: string | null;
  ownerName: string | null;
  approverName: string | null;
  isOverdue: boolean;
}

export interface AllowedAction {
  key: string;
  label: string;
}

export interface Attachment {
  id: string;
  fileName: string;
  contentType: string;
  sizeBytes: number;
  uploadedBy: string;
  uploadedAtUtc: string;
  canDelete: boolean;
}

export interface HistoryEntry {
  id: number;
  timestampUtc: string;
  userName: string;
  actorRole: ApplicationRole | null;
  action: string;
  fromStatus: string | null;
  toStatus: string | null;
  field: string | null;
  oldValue: string | null;
  newValue: string | null;
  comment: string | null;
}

export interface WorkOrderDetail {
  id: string;
  number: string;
  status: WorkOrderStatus;
  title: string;
  description: string;
  source: WorkOrderSource;
  severity: WorkOrderSeverity;
  plant: string;
  line: string | null;
  partNumber: string | null;
  dueDate: string | null;
  containmentAction: string | null;
  rootCause: string | null;
  correctiveActionPlan: string | null;
  verificationNotes: string | null;
  initiator: UserSummary;
  owner: UserSummary | null;
  approver: UserSummary | null;
  allowedActions: AllowedAction[];
  attachments: Attachment[];
  history: HistoryEntry[];
  concurrencyToken: string;
  canAddAttachment: boolean;
}

export interface DashboardSummary {
  dashboardRole: ApplicationRole;
  availableContexts: ApplicationRole[];
  statusCounts: StatusCount[];
  severityCounts: SeverityCount[];
  overdueCount: number;
  recentWorkOrders: WorkOrderListItem[];
}

export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  pageNumber: number;
  pageSize: number;
}

export interface WorkOrderFilters {
  status?: WorkOrderStatus | '';
  severity?: WorkOrderSeverity | '';
  plant?: string;
  overdue?: boolean;
  search?: string;
  includeDeleted?: boolean;
  pageNumber?: number;
  pageSize?: number;
}

export interface CreateWorkOrderRequest {
  title: string;
  description: string;
  source: WorkOrderSource;
  severity: WorkOrderSeverity;
  plant: string;
  line?: string | null;
  partNumber?: string | null;
}

export interface UpdateWorkOrderRequest extends CreateWorkOrderRequest {
  ownerId?: string | null;
  approverId?: string | null;
  dueDate?: string | null;
  containmentAction?: string | null;
  rootCause?: string | null;
  correctiveActionPlan?: string | null;
  verificationNotes?: string | null;
  concurrencyToken: string;
}

export interface TransitionWorkOrderRequest {
  targetStatus: WorkOrderStatus;
  comment?: string | null;
  concurrencyToken: string;
}

export interface SubmitWorkOrderRequest {
  concurrencyToken: string;
}

export interface DeleteWorkOrderRequest {
  reason: string;
  concurrencyToken: string;
}

export const workOrderSources: WorkOrderSource[] = [
  'InternalAudit',
  'CustomerComplaint',
  'ProductionNonconformance',
  'Supplier',
];

export const workOrderSeverities: WorkOrderSeverity[] = ['Low', 'Medium', 'High', 'Critical'];
export const workOrderStatuses: WorkOrderStatus[] = [
  'Draft',
  'Open',
  'Containment',
  'RootCauseAnalysis',
  'CorrectiveAction',
  'Verification',
  'Closed',
  'Cancelled',
];

export const roleLabels: Record<ApplicationRole, string> = {
  Initiator: 'Initiator',
  Owner: 'Owner',
  Approver: 'Approver',
};

export const statusLabels: Record<WorkOrderStatus, string> = {
  Draft: 'Draft',
  Open: 'Open',
  Containment: 'Containment',
  RootCauseAnalysis: 'Root cause analysis',
  CorrectiveAction: 'Corrective action',
  Verification: 'Verification',
  Closed: 'Closed',
  Cancelled: 'Cancelled',
};

export const severityLabels: Record<WorkOrderSeverity, string> = {
  Low: 'Low',
  Medium: 'Medium',
  High: 'High',
  Critical: 'Critical',
};

export const sourceLabels: Record<WorkOrderSource, string> = {
  InternalAudit: 'Internal audit',
  CustomerComplaint: 'Customer complaint',
  ProductionNonconformance: 'Production nonconformance',
  Supplier: 'Supplier',
};
