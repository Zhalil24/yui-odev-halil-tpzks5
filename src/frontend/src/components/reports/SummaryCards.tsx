import { Stack } from '@mui/material';
import type { TransactionSummary } from '../../types/api';
import { formatMoney } from '../../utils/format';
import { StatCard } from '../common/StatCard';

export function SummaryCards({ summary }: { summary: TransactionSummary }) {
  return (
    <Stack direction={{ xs: 'column', md: 'row' }} spacing={2} useFlexGap sx={{ flexWrap: 'wrap', mb: 3 }}>
      <StatCard label="Toplam giriş" value={formatMoney(summary.totalInflow)} hint="Başarılı para yatırma" />
      <StatCard label="Toplam çıkış" value={formatMoney(summary.totalOutflow)} hint="Başarılı para çekme" />
      <StatCard label="Net akış" value={formatMoney(summary.netFlow)} />
      <StatCard label="Transfer hacmi" value={formatMoney(summary.totalTransferVolume)} />
      <StatCard
        label="Başarılı / başarısız"
        value={`${summary.completedCount} / ${summary.failedCount}`}
        hint={`Başarı oranı %${summary.successRate.toLocaleString('tr-TR')}`}
      />
    </Stack>
  );
}
