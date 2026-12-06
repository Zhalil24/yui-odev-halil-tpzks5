import { Typography } from '@mui/material';
import { PageHeader } from '../components/common/PageHeader';
import { useAppSelector } from '../store/hooks';

export function DashboardPage() {
  const email = useAppSelector((state) => state.auth.email);

  return (
    <>
      <PageHeader title="Panel" subtitle={`Hoş geldiniz, ${email ?? ''}`} />
      <Typography color="text.secondary">Hesaplarınız ve işlemleriniz burada listelenecek.</Typography>
    </>
  );
}
