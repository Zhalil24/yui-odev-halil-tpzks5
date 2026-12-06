import type { AccountStatus, ReportPeriod, TransactionStatus, TransactionType } from '../types/api';

export const transactionTypeLabels: Record<TransactionType, string> = {
  Deposit: 'Para yatırma',
  Withdraw: 'Para çekme',
  Transfer: 'Transfer',
};

export const transactionStatusLabels: Record<TransactionStatus, string> = {
  Pending: 'Beklemede',
  Completed: 'Başarılı',
  Failed: 'Başarısız',
};

export const accountStatusLabels: Record<AccountStatus, string> = {
  Active: 'Aktif',
  Passive: 'Pasif',
};

export const reportPeriodLabels: Record<ReportPeriod, string> = {
  Daily: 'Günlük',
  Weekly: 'Haftalık',
  Monthly: 'Aylık',
};
