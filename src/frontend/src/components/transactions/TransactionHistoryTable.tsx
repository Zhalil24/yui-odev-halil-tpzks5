import {
  Paper,
  Table,
  TableBody,
  TableCell,
  TableContainer,
  TableHead,
  TablePagination,
  TableRow,
  TableSortLabel,
  Tooltip,
  Typography,
} from '@mui/material';
import type { AccountTransaction, SortDirection, TransactionSortField } from '../../types/api';
import { formatDateTime, formatMoney } from '../../utils/format';
import { transactionTypeLabels } from '../../utils/labels';
import { TransactionStatusChip } from '../common/StatusChips';

interface TransactionHistoryTableProps {
  transactions: AccountTransaction[];
  currency: string;
  totalCount: number;
  page: number; // 1-based
  pageSize: number;
  sortBy: TransactionSortField;
  sortDirection: SortDirection;
  onPageChange: (page: number) => void;
  onPageSizeChange: (pageSize: number) => void;
  onSortChange: (sortBy: TransactionSortField, sortDirection: SortDirection) => void;
}

export function TransactionHistoryTable({
  transactions,
  currency,
  totalCount,
  page,
  pageSize,
  sortBy,
  sortDirection,
  onPageChange,
  onPageSizeChange,
  onSortChange,
}: TransactionHistoryTableProps) {
  const sortLabel = (field: TransactionSortField, label: string) => (
    <TableSortLabel
      active={sortBy === field}
      direction={sortBy === field ? (sortDirection === 'Asc' ? 'asc' : 'desc') : 'desc'}
      onClick={() => onSortChange(field, sortBy === field && sortDirection === 'Desc' ? 'Asc' : 'Desc')}
    >
      {label}
    </TableSortLabel>
  );

  return (
    <Paper>
      <TableContainer>
        <Table size="small">
          <TableHead>
            <TableRow>
              <TableCell>{sortLabel('CreatedAt', 'Tarih')}</TableCell>
              <TableCell>İşlem no</TableCell>
              <TableCell>Tür</TableCell>
              <TableCell>Karşı hesap</TableCell>
              <TableCell>Açıklama</TableCell>
              <TableCell>Durum</TableCell>
              <TableCell align="right">{sortLabel('Amount', 'Tutar')}</TableCell>
            </TableRow>
          </TableHead>
          <TableBody>
            {transactions.map((transaction) => {
              const isIncoming = transaction.direction === 'In';
              return (
                <TableRow key={transaction.id} hover>
                  <TableCell>{formatDateTime(transaction.createdAt)}</TableCell>
                  <TableCell>{transaction.transactionNo}</TableCell>
                  <TableCell>{transactionTypeLabels[transaction.type]}</TableCell>
                  <TableCell>{transaction.counterpartyAccountId ?? '-'}</TableCell>
                  <TableCell>{transaction.description ?? '-'}</TableCell>
                  <TableCell>
                    <Tooltip title={transaction.failureReason ?? ''}>
                      <span>
                        <TransactionStatusChip status={transaction.status} />
                      </span>
                    </Tooltip>
                  </TableCell>
                  <TableCell
                    align="right"
                    sx={{
                      fontWeight: 600,
                      color: transaction.status !== 'Completed' ? 'text.disabled' : isIncoming ? 'success.main' : 'error.main',
                    }}
                  >
                    {isIncoming ? '+' : '-'}
                    {formatMoney(transaction.amount, currency)}
                  </TableCell>
                </TableRow>
              );
            })}
            {transactions.length === 0 && (
              <TableRow>
                <TableCell colSpan={7}>
                  <Typography color="text.secondary" sx={{ py: 2, textAlign: 'center' }}>
                    İşlem bulunamadı.
                  </Typography>
                </TableCell>
              </TableRow>
            )}
          </TableBody>
        </Table>
      </TableContainer>
      <TablePagination
        component="div"
        count={totalCount}
        page={page - 1}
        rowsPerPage={pageSize}
        rowsPerPageOptions={[10, 20, 50]}
        onPageChange={(_, newPage) => onPageChange(newPage + 1)}
        onRowsPerPageChange={(event) => onPageSizeChange(Number(event.target.value))}
        labelRowsPerPage="Sayfa başına"
      />
    </Paper>
  );
}
