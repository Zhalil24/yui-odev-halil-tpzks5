import { useEffect, useState } from 'react';
import { useNavigate } from 'react-router';
import { Button, Stack, Typography } from '@mui/material';
import AddIcon from '@mui/icons-material/Add';
import type { ApiError } from '../../api/apiError';
import { useAppDispatch, useAppSelector } from '../../store/hooks';
import { createAccount, fetchCustomerAccounts } from '../../store/slices/accountsSlice';
import { notifyError, notifySuccess } from '../../store/slices/notificationSlice';
import { formatMoney } from '../../utils/format';
import { AccountsTable } from './AccountsTable';
import { LoadingState } from '../common/LoadingState';
import { ErrorAlert } from '../common/ErrorAlert';

interface CustomerAccountsPanelProps {
  customerId: number;
}

/** Accounts of one customer with an "open account" action. Used on the dashboard and the customer page. */
export function CustomerAccountsPanel({ customerId }: CustomerAccountsPanelProps) {
  const dispatch = useAppDispatch();
  const navigate = useNavigate();
  const { customerAccountsFor, customerAccounts, customerAccountsStatus, customerAccountsError } = useAppSelector(
    (state) => state.accounts,
  );
  const [creating, setCreating] = useState(false);

  useEffect(() => {
    dispatch(fetchCustomerAccounts(customerId));
  }, [dispatch, customerId]);

  const accounts = customerAccountsFor === customerId ? customerAccounts : [];
  const totalBalance = accounts.reduce((sum, account) => sum + account.balance, 0);

  const handleCreate = async () => {
    setCreating(true);
    try {
      const account = await dispatch(createAccount({ customerId })).unwrap();
      dispatch(notifySuccess(`${account.accountNo} numaralı hesap açıldı.`));
    } catch (error) {
      dispatch(notifyError((error as ApiError).message));
    } finally {
      setCreating(false);
    }
  };

  return (
    <Stack spacing={2}>
      <Stack direction="row" sx={{ justifyContent: 'space-between', alignItems: 'center' }}>
        <Typography variant="h6">
          Hesaplar{' '}
          <Typography component="span" color="text.secondary">
            · Toplam {formatMoney(totalBalance)}
          </Typography>
        </Typography>
        <Button variant="outlined" startIcon={<AddIcon />} onClick={handleCreate} loading={creating}>
          Yeni hesap aç
        </Button>
      </Stack>

      {customerAccountsError && (
        <ErrorAlert message={customerAccountsError} onRetry={() => dispatch(fetchCustomerAccounts(customerId))} />
      )}
      {customerAccountsStatus === 'loading' && accounts.length === 0 ? (
        <LoadingState />
      ) : (
        <AccountsTable accounts={accounts} onSelect={(account) => navigate(`/accounts/${account.id}`)} />
      )}
    </Stack>
  );
}
