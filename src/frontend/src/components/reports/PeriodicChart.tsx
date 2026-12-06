import { Paper, Typography } from '@mui/material';
import { Bar, BarChart, CartesianGrid, Legend, ResponsiveContainer, Tooltip, XAxis, YAxis } from 'recharts';
import type { PeriodicReportItem, ReportPeriod } from '../../types/api';
import { formatMoney } from '../../utils/format';

interface PeriodicChartProps {
  items: PeriodicReportItem[];
  period: ReportPeriod;
}

const dayFormatter = new Intl.DateTimeFormat('tr-TR', { day: '2-digit', month: '2-digit', timeZone: 'UTC' });
const monthFormatter = new Intl.DateTimeFormat('tr-TR', { month: 'short', year: 'numeric', timeZone: 'UTC' });

export function PeriodicChart({ items, period }: PeriodicChartProps) {
  const formatter = period === 'Monthly' ? monthFormatter : dayFormatter;
  const data = items.map((item) => ({
    label: formatter.format(new Date(item.periodStart)),
    deposit: item.depositAmount,
    withdraw: item.withdrawAmount,
    transfer: item.transferAmount,
  }));

  return (
    <Paper sx={{ p: 2, mb: 3 }}>
      <Typography variant="subtitle1" sx={{ mb: 2, fontWeight: 600 }}>
        İşlem hacmi
      </Typography>
      <ResponsiveContainer width="100%" height={320}>
        <BarChart data={data}>
          <CartesianGrid strokeDasharray="3 3" vertical={false} />
          <XAxis dataKey="label" fontSize={12} />
          <YAxis fontSize={12} width={90} tickFormatter={(value) => formatMoney(Number(value))} />
          <Tooltip formatter={(value) => formatMoney(Number(value))} />
          <Legend />
          <Bar dataKey="deposit" name="Yatırma" fill="#0f9d8a" />
          <Bar dataKey="withdraw" name="Çekme" fill="#d9534f" />
          <Bar dataKey="transfer" name="Transfer" fill="#1f4e79" />
        </BarChart>
      </ResponsiveContainer>
    </Paper>
  );
}
