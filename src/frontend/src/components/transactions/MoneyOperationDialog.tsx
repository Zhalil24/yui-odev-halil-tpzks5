import { useState, type FormEvent } from 'react';
import { Alert, Button, Dialog, DialogActions, DialogContent, DialogTitle, InputAdornment, Stack, TextField } from '@mui/material';
import type { ApiError } from '../../api/apiError';
import type { Account } from '../../types/api';
import { useAppDispatch } from '../../store/hooks';
import { deposit, withdraw } from '../../store/slices/transactionsSlice';
import { notifySuccess } from '../../store/slices/notificationSlice';
import { formatMoney } from '../../utils/format';
import { parseAmount, validateAmount } from '../../utils/validation';

export type MoneyOperation = 'deposit' | 'withdraw';

interface MoneyOperationDialogProps {
  open: boolean;
  operation: MoneyOperation;
  account: Account;
  onClose: () => void;
  onCompleted: () => void;
}

const titles: Record<MoneyOperation, string> = { deposit: 'Para yatır', withdraw: 'Para çek' };

export function MoneyOperationDialog({ open, operation, account, onClose, onCompleted }: MoneyOperationDialogProps) {
  const dispatch = useAppDispatch();
  const [amount, setAmount] = useState('');
  const [description, setDescription] = useState('');
  const [submitting, setSubmitting] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const reset = () => {
    setAmount('');
    setDescription('');
    setError(null);
  };

  const handleClose = () => {
    reset();
    onClose();
  };

  const handleSubmit = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault();
    const validationError = validateAmount(amount);
    if (validationError) {
      setError(validationError);
      return;
    }

    setSubmitting(true);
    setError(null);
    const request = { amount: parseAmount(amount), description: description.trim() || null };
    try {
      const action = operation === 'deposit'
        ? deposit({ accountId: account.id, request })
        : withdraw({ accountId: account.id, request });
      const transaction = await dispatch(action).unwrap();
      dispatch(notifySuccess(`${titles[operation]} başarılı (${transaction.transactionNo}).`));
      reset();
      onCompleted();
    } catch (caught) {
      setError((caught as ApiError).message);
    } finally {
      setSubmitting(false);
    }
  };

  return (
    <Dialog open={open} onClose={handleClose} fullWidth maxWidth="xs">
      <form onSubmit={handleSubmit}>
        <DialogTitle>{titles[operation]}</DialogTitle>
        <DialogContent>
          <Stack spacing={2} sx={{ mt: 1 }}>
            <Alert severity="info">
              {account.accountNo} · Bakiye {formatMoney(account.balance, account.currency)}
            </Alert>
            {error && <Alert severity="error">{error}</Alert>}
            <TextField
              label="Tutar"
              value={amount}
              onChange={(event) => setAmount(event.target.value)}
              required
              autoFocus
              slotProps={{
                input: { endAdornment: <InputAdornment position="end">{account.currency}</InputAdornment> },
                htmlInput: { inputMode: 'decimal' },
              }}
            />
            <TextField
              label="Açıklama"
              value={description}
              onChange={(event) => setDescription(event.target.value)}
              slotProps={{ htmlInput: { maxLength: 250 } }}
            />
          </Stack>
        </DialogContent>
        <DialogActions>
          <Button onClick={handleClose}>Vazgeç</Button>
          <Button type="submit" variant="contained" loading={submitting}>
            Onayla
          </Button>
        </DialogActions>
      </form>
    </Dialog>
  );
}
