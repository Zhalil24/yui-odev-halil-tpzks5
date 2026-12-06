import { Chip } from '@mui/material';
import type { AccountStatus, TransactionStatus } from '../../types/api';
import { accountStatusLabels, transactionStatusLabels } from '../../utils/labels';

export function AccountStatusChip({ status }: { status: AccountStatus }) {
  return (
    <Chip
      size="small"
      label={accountStatusLabels[status]}
      color={status === 'Active' ? 'success' : 'default'}
      variant="outlined"
    />
  );
}

const transactionStatusColors: Record<TransactionStatus, 'success' | 'error' | 'warning'> = {
  Completed: 'success',
  Failed: 'error',
  Pending: 'warning',
};

export function TransactionStatusChip({ status }: { status: TransactionStatus }) {
  return <Chip size="small" label={transactionStatusLabels[status]} color={transactionStatusColors[status]} variant="outlined" />;
}
