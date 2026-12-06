import { useState } from 'react';
import { Button, MenuItem, Paper, Stack, TextField } from '@mui/material';
import type { TransactionHistoryQuery, TransactionStatus, TransactionType } from '../../types/api';
import { toUtcEndOfDayExclusive, toUtcStartOfDay } from '../../utils/format';
import { transactionStatusLabels, transactionTypeLabels } from '../../utils/labels';

type FilterValues = Pick<TransactionHistoryQuery, 'from' | 'to' | 'type' | 'status' | 'minAmount' | 'maxAmount'>;

interface TransactionFiltersProps {
  onApply: (filters: FilterValues) => void;
}

interface FormState {
  fromDate: string;
  toDate: string;
  type: TransactionType | '';
  status: TransactionStatus | '';
  minAmount: string;
  maxAmount: string;
}

const emptyForm: FormState = { fromDate: '', toDate: '', type: '', status: '', minAmount: '', maxAmount: '' };

const toNumber = (value: string): number | undefined => (value.trim() ? Number(value.replace(',', '.')) : undefined);

/** Filter form for the transaction history. Dates are inclusive in the UI and converted to the API's [from, to). */
export function TransactionFilters({ onApply }: TransactionFiltersProps) {
  const [form, setForm] = useState<FormState>(emptyForm);

  const set = <K extends keyof FormState>(field: K, value: FormState[K]) =>
    setForm((current) => ({ ...current, [field]: value }));

  const apply = (values: FormState) =>
    onApply({
      from: values.fromDate ? toUtcStartOfDay(values.fromDate) : undefined,
      to: values.toDate ? toUtcEndOfDayExclusive(values.toDate) : undefined,
      type: values.type || undefined,
      status: values.status || undefined,
      minAmount: toNumber(values.minAmount),
      maxAmount: toNumber(values.maxAmount),
    });

  const clear = () => {
    setForm(emptyForm);
    apply(emptyForm);
  };

  return (
    <Paper sx={{ p: 2, mb: 2 }}>
      <Stack direction={{ xs: 'column', md: 'row' }} spacing={1.5} sx={{ alignItems: { md: 'center' }, flexWrap: 'wrap' }} useFlexGap>
        <TextField
          label="Başlangıç"
          type="date"
          size="small"
          value={form.fromDate}
          onChange={(event) => set('fromDate', event.target.value)}
          slotProps={{ inputLabel: { shrink: true } }}
        />
        <TextField
          label="Bitiş"
          type="date"
          size="small"
          value={form.toDate}
          onChange={(event) => set('toDate', event.target.value)}
          slotProps={{ inputLabel: { shrink: true } }}
        />
        <TextField
          select
          label="Tür"
          size="small"
          value={form.type}
          onChange={(event) => set('type', event.target.value as FormState['type'])}
          sx={{ minWidth: 150 }}
        >
          <MenuItem value="">Tümü</MenuItem>
          {Object.entries(transactionTypeLabels).map(([value, label]) => (
            <MenuItem key={value} value={value}>
              {label}
            </MenuItem>
          ))}
        </TextField>
        <TextField
          select
          label="Durum"
          size="small"
          value={form.status}
          onChange={(event) => set('status', event.target.value as FormState['status'])}
          sx={{ minWidth: 140 }}
        >
          <MenuItem value="">Tümü</MenuItem>
          {Object.entries(transactionStatusLabels).map(([value, label]) => (
            <MenuItem key={value} value={value}>
              {label}
            </MenuItem>
          ))}
        </TextField>
        <TextField
          label="Min tutar"
          size="small"
          value={form.minAmount}
          onChange={(event) => set('minAmount', event.target.value)}
          sx={{ width: 120 }}
          slotProps={{ htmlInput: { inputMode: 'decimal' } }}
        />
        <TextField
          label="Max tutar"
          size="small"
          value={form.maxAmount}
          onChange={(event) => set('maxAmount', event.target.value)}
          sx={{ width: 120 }}
          slotProps={{ htmlInput: { inputMode: 'decimal' } }}
        />
        <Button variant="contained" onClick={() => apply(form)}>
          Filtrele
        </Button>
        <Button onClick={clear}>Temizle</Button>
      </Stack>
    </Paper>
  );
}
