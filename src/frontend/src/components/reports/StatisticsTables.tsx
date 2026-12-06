import { Paper, Stack, Table, TableBody, TableCell, TableHead, TableRow, Typography } from '@mui/material';
import type { TransactionSummary } from '../../types/api';
import { formatMoney } from '../../utils/format';
import { transactionTypeLabels } from '../../utils/labels';

/** Success / failure counts per transaction type and the most frequent failure reasons. */
export function StatisticsTables({ summary }: { summary: TransactionSummary }) {
  return (
    <Stack direction={{ xs: 'column', md: 'row' }} spacing={2}>
      <Paper sx={{ flex: 2 }}>
        <Typography variant="subtitle1" sx={{ p: 2, pb: 0, fontWeight: 600 }}>
          İşlem türüne göre
        </Typography>
        <Table size="small">
          <TableHead>
            <TableRow>
              <TableCell>Tür</TableCell>
              <TableCell align="right">Başarılı</TableCell>
              <TableCell align="right">Başarısız</TableCell>
              <TableCell align="right">Tutar</TableCell>
            </TableRow>
          </TableHead>
          <TableBody>
            {summary.byType.map((row) => (
              <TableRow key={row.type}>
                <TableCell>{transactionTypeLabels[row.type]}</TableCell>
                <TableCell align="right">{row.completedCount}</TableCell>
                <TableCell align="right">{row.failedCount}</TableCell>
                <TableCell align="right">{formatMoney(row.completedAmount)}</TableCell>
              </TableRow>
            ))}
          </TableBody>
        </Table>
      </Paper>

      <Paper sx={{ flex: 1 }}>
        <Typography variant="subtitle1" sx={{ p: 2, pb: 0, fontWeight: 600 }}>
          En sık hata nedenleri
        </Typography>
        <Table size="small">
          <TableBody>
            {summary.topFailureReasons.map((row) => (
              <TableRow key={row.reason}>
                <TableCell>{row.reason}</TableCell>
                <TableCell align="right">{row.count}</TableCell>
              </TableRow>
            ))}
            {summary.topFailureReasons.length === 0 && (
              <TableRow>
                <TableCell>
                  <Typography color="text.secondary">Başarısız işlem yok.</Typography>
                </TableCell>
              </TableRow>
            )}
          </TableBody>
        </Table>
      </Paper>
    </Stack>
  );
}
