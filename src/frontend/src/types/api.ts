// Mirrors the backend DTOs (YuiHalil.Dto / YuiHalil.Model). Enums are sent as strings.

export type UserRole = 'Admin' | 'Customer';
export type AccountStatus = 'Active' | 'Passive';
export type TransactionType = 'Deposit' | 'Withdraw' | 'Transfer';
export type TransactionStatus = 'Pending' | 'Completed' | 'Failed';
export type TransactionDirection = 'In' | 'Out';
export type ReportPeriod = 'Daily' | 'Weekly' | 'Monthly';
export type SortDirection = 'Asc' | 'Desc';
export type TransactionSortField = 'CreatedAt' | 'Amount';

export interface PagedResult<T> {
  items: T[];
  page: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
}

export interface PageQuery {
  page: number;
  pageSize: number;
}

// ---- Auth
export interface LoginRequest {
  email: string;
  password: string;
}

export interface LoginResponse {
  accessToken: string;
  expiresAt: string;
  role: UserRole;
  customerId: number | null;
}

// ---- Customers
export interface Customer {
  id: number;
  firstName: string;
  lastName: string;
  email: string;
  phoneNumber: string | null;
  createdAt: string;
  updatedAt: string | null;
}

export interface CreateCustomerRequest {
  firstName: string;
  lastName: string;
  email: string;
  phoneNumber: string | null;
  password: string;
}

export interface CustomerListQuery extends PageQuery {
  search?: string;
}

// ---- Accounts
export interface Account {
  id: number;
  accountNo: string;
  customerId: number;
  currency: string;
  balance: number;
  status: AccountStatus;
  createdAt: string;
  updatedAt: string | null;
}

export interface CreateAccountRequest {
  customerId: number;
  currency?: string | null;
}

// ---- Transactions
export interface Transaction {
  id: number;
  transactionNo: string;
  type: TransactionType;
  status: TransactionStatus;
  sourceAccountId: number | null;
  targetAccountId: number | null;
  amount: number;
  description: string | null;
  failureReason: string | null;
  createdAt: string;
  completedAt: string | null;
}

export interface AccountTransaction {
  id: number;
  transactionNo: string;
  type: TransactionType;
  status: TransactionStatus;
  direction: TransactionDirection;
  /** Sender of an incoming transfer, receiver of an outgoing one. */
  counterpartyAccountId: number | null;
  counterpartyAccountNo: string | null;
  counterpartyName: string | null;
  amount: number;
  description: string | null;
  failureReason: string | null;
  createdAt: string;
  completedAt: string | null;
}

export interface TransactionParty {
  accountId: number;
  accountNo: string;
  customerName: string;
}

export interface TransactionDetail {
  id: number;
  transactionNo: string;
  type: TransactionType;
  status: TransactionStatus;
  amount: number;
  currency: string;
  description: string | null;
  failureReason: string | null;
  createdAt: string;
  completedAt: string | null;
  source: TransactionParty | null;
  target: TransactionParty | null;
}

export interface CashOperationRequest {
  amount: number;
  description?: string | null;
}

export interface TransferRequest {
  sourceAccountId: number;
  /** Receiver account number, e.g. YH0000000001. */
  targetAccountNo: string;
  amount: number;
  description?: string | null;
}

export interface TransactionHistoryQuery extends PageQuery {
  from?: string;
  to?: string;
  type?: TransactionType;
  status?: TransactionStatus;
  minAmount?: number;
  maxAmount?: number;
  sortBy?: TransactionSortField;
  sortDirection?: SortDirection;
}

// ---- Reports
export interface DateRangeQuery {
  from?: string;
  to?: string;
}

export interface PeriodicReportQuery extends DateRangeQuery {
  period: ReportPeriod;
}

export interface TypeStatistic {
  type: TransactionType;
  completedCount: number;
  failedCount: number;
  completedAmount: number;
}

export interface FailureReasonStatistic {
  reason: string;
  count: number;
}

export interface TransactionSummary {
  from: string;
  to: string;
  totalInflow: number;
  totalOutflow: number;
  netFlow: number;
  totalTransferVolume: number;
  completedCount: number;
  failedCount: number;
  successRate: number;
  byType: TypeStatistic[];
  topFailureReasons: FailureReasonStatistic[];
}

export interface PeriodicReportItem {
  periodStart: string;
  depositAmount: number;
  withdrawAmount: number;
  transferAmount: number;
  completedCount: number;
  failedCount: number;
}
