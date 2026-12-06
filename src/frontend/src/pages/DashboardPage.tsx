import { useEffect } from 'react';
import { Link } from 'react-router';
import { Button, Stack, Typography } from '@mui/material';
import { PageHeader } from '../components/common/PageHeader';
import { LoadingState } from '../components/common/LoadingState';
import { CustomerAccountsPanel } from '../components/accounts/CustomerAccountsPanel';
import { SummaryCards } from '../components/reports/SummaryCards';
import { useAppDispatch, useAppSelector } from '../store/hooks';
import { selectIsAdmin } from '../store/slices/authSlice';
import { fetchSummary } from '../store/slices/reportsSlice';

function AdminDashboard() {
  const dispatch = useAppDispatch();
  const summary = useAppSelector((state) => state.reports.summary);

  useEffect(() => {
    dispatch(fetchSummary({}));
  }, [dispatch]);

  return (
    <>
      <Typography variant="h6" sx={{ mb: 1.5 }}>
        Son 30 gün
      </Typography>
      {summary ? <SummaryCards summary={summary} /> : <LoadingState />}
      <Stack direction="row" spacing={1}>
        <Button component={Link} to="/customers" variant="contained">
          Müşteriler
        </Button>
        <Button component={Link} to="/reports" variant="outlined">
          Raporlar
        </Button>
      </Stack>
    </>
  );
}

export function DashboardPage() {
  const email = useAppSelector((state) => state.auth.email);
  const customerId = useAppSelector((state) => state.auth.customerId);
  const isAdmin = useAppSelector(selectIsAdmin);

  return (
    <>
      <PageHeader title="Panel" subtitle={`Hoş geldiniz, ${email ?? ''}`} />
      {isAdmin ? <AdminDashboard /> : customerId !== null && <CustomerAccountsPanel customerId={customerId} />}
    </>
  );
}
