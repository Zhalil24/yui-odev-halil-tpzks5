import {
  IconButton,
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
import ReceiptLongOutlinedIcon from '@mui/icons-material/ReceiptLongOutlined';
import FileDownloadOutlinedIcon from '@mui/icons-material/FileDownloadOutlined';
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
  onViewReceipt: (transaction: AccountTransaction) => void;
  onDownloadReceipt: (transaction: AccountTransaction) => void;
}

/** Sender / receiver of a transfer; deposits and withdrawals have no counterparty. */
function Counterparty({ transaction }: { transaction: AccountTransaction }) {
  if (!transaction.counterpartyAccountNo) {
    return <>-</>;
  }

  return (
    <>
      <Typography variant="caption" color="text.secondary" component="div">
        {transaction.direction === 'In' ? 'Gönderen' : 'Alıcı'}
      </Typography>
      <Typography variant="body2" component="div">
        {transaction.counterpartyName}
      </Typography>
      <Typography variant="caption" color="text.secondary" component="div">
        {transaction.counterpartyAccountNo}
      </Typography>
    </>
  );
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
  onViewReceipt,
  onDownloadReceipt,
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
              <TableCell>Karşı taraf</TableCell>
              <TableCell>Açıklama</TableCell>
              <TableCell>Durum</TableCell>
              <TableCell align="right">{sortLabel('Amount', 'Tutar')}</TableCell>
              <TableCell align="center">Dekont</TableCell>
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
                  <TableCell>
                    <Counterparty transaction={transaction} />
                  </TableCell>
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
                  <TableCell align="center" sx={{ whiteSpace: 'nowrap' }}>
                    {transaction.status === 'Completed' ? (
                      <>
                        <Tooltip title="Dekontu görüntüle">
                          <IconButton size="small" onClick={() => onViewReceipt(transaction)}>
                            <ReceiptLongOutlinedIcon fontSize="small" />
                          </IconButton>
                        </Tooltip>
                        <Tooltip title="Dekontu indir">
                          <IconButton size="small" onClick={() => onDownloadReceipt(transaction)}>
                            <FileDownloadOutlinedIcon fontSize="small" />
                          </IconButton>
                        </Tooltip>
                      </>
                    ) : (
                      '-'
                    )}
                  </TableCell>
                </TableRow>
              );
            })}
            {transactions.length === 0 && (
              <TableRow>
                <TableCell colSpan={8}>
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
