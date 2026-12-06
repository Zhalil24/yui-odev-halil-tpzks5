import { useEffect } from 'react';
import { useParams } from 'react-router';
import { Paper, Stack, Typography } from '@mui/material';
import { PageHeader } from '../../components/common/PageHeader';
import { LoadingState } from '../../components/common/LoadingState';
import { ErrorAlert } from '../../components/common/ErrorAlert';
import { CustomerAccountsPanel } from '../../components/accounts/CustomerAccountsPanel';
import { useAppDispatch, useAppSelector } from '../../store/hooks';
import { fetchCustomer } from '../../store/slices/customersSlice';
import { formatDate } from '../../utils/format';

function InfoRow({ label, value }: { label: string; value: string }) {
  return (
    <Stack>
      <Typography variant="caption" color="text.secondary">
        {label}
      </Typography>
      <Typography>{value}</Typography>
    </Stack>
  );
}

export function CustomerDetailPage() {
  const dispatch = useAppDispatch();
  const customerId = Number(useParams().customerId);
  const { selected, selectedStatus, selectedError } = useAppSelector((state) => state.customers);

  useEffect(() => {
    dispatch(fetchCustomer(customerId));
  }, [dispatch, customerId]);

  const customer = selected?.id === customerId ? selected : null;

  if (selectedError) {
    return <ErrorAlert message={selectedError} onRetry={() => dispatch(fetchCustomer(customerId))} />;
  }

  if (!customer || selectedStatus === 'loading') {
    return <LoadingState />;
  }

  return (
    <>
      <PageHeader title={`${customer.firstName} ${customer.lastName}`} subtitle={`Müşteri #${customer.id}`} />

      <Paper sx={{ p: 2.5, mb: 3 }}>
        <Stack direction={{ xs: 'column', sm: 'row' }} spacing={4}>
          <InfoRow label="E-posta" value={customer.email} />
          <InfoRow label="Telefon" value={customer.phoneNumber ?? '-'} />
          <InfoRow label="Kayıt tarihi" value={formatDate(customer.createdAt)} />
        </Stack>
      </Paper>

      <CustomerAccountsPanel customerId={customer.id} />
    </>
  );
}
