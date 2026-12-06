import { Link } from 'react-router';
import { Button, Typography } from '@mui/material';
import { PageHeader } from '../components/common/PageHeader';
import { CustomerAccountsPanel } from '../components/accounts/CustomerAccountsPanel';
import { useAppSelector } from '../store/hooks';
import { selectIsAdmin } from '../store/slices/authSlice';

export function DashboardPage() {
  const email = useAppSelector((state) => state.auth.email);
  const customerId = useAppSelector((state) => state.auth.customerId);
  const isAdmin = useAppSelector(selectIsAdmin);

  return (
    <>
      <PageHeader title="Panel" subtitle={`Hoş geldiniz, ${email ?? ''}`} />

      {customerId !== null && <CustomerAccountsPanel customerId={customerId} />}

      {isAdmin && (
        <>
          <Typography color="text.secondary" sx={{ mb: 2 }}>
            Müşteri ve hesap işlemleri için müşteri listesini kullanın.
          </Typography>
          <Button component={Link} to="/customers" variant="contained">
            Müşterilere git
          </Button>
        </>
      )}
    </>
  );
}
