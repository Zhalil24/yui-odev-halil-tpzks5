import { useCallback, useEffect, useState } from 'react';
import { Link, useParams } from 'react-router';
import { Button, Stack, Typography } from '@mui/material';
import CallReceivedIcon from '@mui/icons-material/CallReceived';
import CallMadeIcon from '@mui/icons-material/CallMade';
import SwapHorizIcon from '@mui/icons-material/SwapHoriz';
import type { ApiError } from '../../api/apiError';
import { transactionsApi } from '../../api/transactionsApi';
import type { AccountTransaction } from '../../types/api';
import { downloadBlob, receiptFileName } from '../../utils/download';
import { ReceiptDialog } from '../../components/transactions/ReceiptDialog';
import { PageHeader } from '../../components/common/PageHeader';
import { LoadingState } from '../../components/common/LoadingState';
import { ErrorAlert } from '../../components/common/ErrorAlert';
import { StatCard } from '../../components/common/StatCard';
import { AccountStatusChip } from '../../components/common/StatusChips';
import { MoneyOperationDialog, type MoneyOperation } from '../../components/transactions/MoneyOperationDialog';
import { TransferDialog } from '../../components/transactions/TransferDialog';
import { TransactionFilters } from '../../components/transactions/TransactionFilters';
import { TransactionHistoryTable } from '../../components/transactions/TransactionHistoryTable';
import { useAppDispatch, useAppSelector } from '../../store/hooks';
import { selectIsAdmin } from '../../store/slices/authSlice';
import { fetchAccount, updateAccountStatus } from '../../store/slices/accountsSlice';
import { fetchHistory, resetHistory, setHistoryQuery } from '../../store/slices/transactionsSlice';
import { notifyError, notifySuccess } from '../../store/slices/notificationSlice';
import { formatDate, formatMoney } from '../../utils/format';

type OpenDialog = MoneyOperation | 'transfer' | null;

export function AccountDetailPage() {
  const dispatch = useAppDispatch();
  const accountId = Number(useParams().accountId);
  const isAdmin = useAppSelector(selectIsAdmin);
  const { selected, selectedStatus, selectedError } = useAppSelector((state) => state.accounts);
  const { accountId: historyAccountId, query, history, historyStatus, historyError } = useAppSelector(
    (state) => state.transactions,
  );
  const [openDialog, setOpenDialog] = useState<OpenDialog>(null);
  const [statusUpdating, setStatusUpdating] = useState(false);
  const [receiptTransaction, setReceiptTransaction] = useState<AccountTransaction | null>(null);

  const account = selected?.id === accountId ? selected : null;

  // Opening another account starts with default history filters.
  useEffect(() => {
    dispatch(fetchAccount(accountId));
    dispatch(resetHistory(accountId));
  }, [dispatch, accountId]);

  // The history reloads whenever its filters, sorting or page change.
  useEffect(() => {
    if (historyAccountId === accountId) {
      dispatch(fetchHistory({ accountId, query }));
    }
  }, [dispatch, accountId, historyAccountId, query]);

  const refresh = useCallback(() => {
    dispatch(fetchAccount(accountId));
    dispatch(fetchHistory({ accountId, query }));
  }, [dispatch, accountId, query]);

  const handleCompleted = () => {
    setOpenDialog(null);
    refresh();
  };

  const toggleStatus = async () => {
    if (!account) return;
    setStatusUpdating(true);
    try {
      const status = account.status === 'Active' ? 'Passive' : 'Active';
      await dispatch(updateAccountStatus({ id: account.id, status })).unwrap();
      dispatch(notifySuccess(status === 'Active' ? 'Hesap aktifleştirildi.' : 'Hesap pasife alındı.'));
    } catch (error) {
      dispatch(notifyError((error as ApiError).message));
    } finally {
      setStatusUpdating(false);
    }
  };

  const downloadReceipt = async (transaction: AccountTransaction) => {
    try {
      const pdf = await transactionsApi.getReceipt(transaction.id);
      downloadBlob(pdf, receiptFileName(transaction.transactionNo));
    } catch (error) {
      dispatch(notifyError((error as ApiError).message));
    }
  };

  if (selectedError && !account) {
    return <ErrorAlert message={selectedError} onRetry={() => dispatch(fetchAccount(accountId))} />;
  }

  if (!account) {
    return selectedStatus === 'loading' ? <LoadingState /> : null;
  }

  const isActive = account.status === 'Active';

  return (
    <>
      <PageHeader
        title={`Hesap ${account.accountNo}`}
        subtitle={
          <>
            Hesap ID {account.id} ·{' '}
            <Link to={`/customers/${account.customerId}`}>Müşteri #{account.customerId}</Link>
          </>
        }
        actions={
          <>
            <Button variant="contained" startIcon={<CallReceivedIcon />} disabled={!isActive} onClick={() => setOpenDialog('deposit')}>
              Para yatır
            </Button>
            <Button variant="outlined" startIcon={<CallMadeIcon />} disabled={!isActive} onClick={() => setOpenDialog('withdraw')}>
              Para çek
            </Button>
            <Button variant="outlined" startIcon={<SwapHorizIcon />} disabled={!isActive} onClick={() => setOpenDialog('transfer')}>
              Transfer
            </Button>
          </>
        }
      />

      <Stack direction={{ xs: 'column', md: 'row' }} spacing={2} sx={{ mb: 3 }}>
        <StatCard label="Bakiye" value={formatMoney(account.balance, account.currency)} hint={account.currency} />
        <StatCard
          label="Durum"
          value={<AccountStatusChip status={account.status} />}
          hint={
            isAdmin ? (
              <Button size="small" onClick={toggleStatus} loading={statusUpdating} sx={{ mt: 1, px: 0 }}>
                {isActive ? 'Pasife al' : 'Aktifleştir'}
              </Button>
            ) : undefined
          }
        />
        <StatCard label="Açılış tarihi" value={formatDate(account.createdAt)} />
      </Stack>

      <Typography variant="h6" sx={{ mb: 1.5 }}>
        İşlem geçmişi
      </Typography>
      <TransactionFilters onApply={(filters) => dispatch(setHistoryQuery({ ...filters, page: 1 }))} />

      {historyError && <ErrorAlert message={historyError} onRetry={refresh} />}
      {historyStatus === 'loading' && !history ? (
        <LoadingState />
      ) : (
        history && (
          <TransactionHistoryTable
            transactions={history.items}
            currency={account.currency}
            totalCount={history.totalCount}
            page={query.page}
            pageSize={query.pageSize}
            sortBy={query.sortBy ?? 'CreatedAt'}
            sortDirection={query.sortDirection ?? 'Desc'}
            onPageChange={(page) => dispatch(setHistoryQuery({ page }))}
            onPageSizeChange={(pageSize) => dispatch(setHistoryQuery({ pageSize, page: 1 }))}
            onSortChange={(sortBy, sortDirection) => dispatch(setHistoryQuery({ sortBy, sortDirection, page: 1 }))}
            onViewReceipt={setReceiptTransaction}
            onDownloadReceipt={downloadReceipt}
          />
        )
      )}

      <MoneyOperationDialog
        open={openDialog === 'deposit' || openDialog === 'withdraw'}
        operation={openDialog === 'withdraw' ? 'withdraw' : 'deposit'}
        account={account}
        onClose={() => setOpenDialog(null)}
        onCompleted={handleCompleted}
      />
      <TransferDialog
        open={openDialog === 'transfer'}
        sourceAccount={account}
        onClose={() => setOpenDialog(null)}
        onCompleted={handleCompleted}
      />
      <ReceiptDialog transaction={receiptTransaction} onClose={() => setReceiptTransaction(null)} />
    </>
  );
}
