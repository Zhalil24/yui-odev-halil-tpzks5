import { Paper, Table, TableBody, TableCell, TableContainer, TableHead, TableRow, Typography } from '@mui/material';
import type { Account } from '../../types/api';
import { formatDate, formatMoney } from '../../utils/format';
import { AccountStatusChip } from '../common/StatusChips';

interface AccountsTableProps {
  accounts: Account[];
  onSelect: (account: Account) => void;
}

export function AccountsTable({ accounts, onSelect }: AccountsTableProps) {
  return (
    <TableContainer component={Paper}>
      <Table size="small">
        <TableHead>
          <TableRow>
            <TableCell>Hesap ID</TableCell>
            <TableCell>Hesap no</TableCell>
            <TableCell>Durum</TableCell>
            <TableCell>Açılış</TableCell>
            <TableCell align="right">Bakiye</TableCell>
          </TableRow>
        </TableHead>
        <TableBody>
          {accounts.map((account) => (
            <TableRow key={account.id} hover sx={{ cursor: 'pointer' }} onClick={() => onSelect(account)}>
              <TableCell>{account.id}</TableCell>
              <TableCell>{account.accountNo}</TableCell>
              <TableCell>
                <AccountStatusChip status={account.status} />
              </TableCell>
              <TableCell>{formatDate(account.createdAt)}</TableCell>
              <TableCell align="right">{formatMoney(account.balance, account.currency)}</TableCell>
            </TableRow>
          ))}
          {accounts.length === 0 && (
            <TableRow>
              <TableCell colSpan={5}>
                <Typography color="text.secondary" sx={{ py: 2, textAlign: 'center' }}>
                  Henüz hesap yok.
                </Typography>
              </TableCell>
            </TableRow>
          )}
        </TableBody>
      </Table>
    </TableContainer>
  );
}
