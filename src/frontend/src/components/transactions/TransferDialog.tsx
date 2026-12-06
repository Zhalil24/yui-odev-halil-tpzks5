import { useState, type FormEvent } from 'react';
import { Alert, Button, Dialog, DialogActions, DialogContent, DialogTitle, InputAdornment, Stack, TextField } from '@mui/material';
import type { ApiError } from '../../api/apiError';
import type { Account } from '../../types/api';
import { useAppDispatch } from '../../store/hooks';
import { transfer } from '../../store/slices/transactionsSlice';
import { notifySuccess } from '../../store/slices/notificationSlice';
import { formatMoney } from '../../utils/format';
import { parseAmount, validateAmount } from '../../utils/validation';

interface TransferDialogProps {
  open: boolean;
  sourceAccount: Account;
  onClose: () => void;
  onCompleted: () => void;
}

const ACCOUNT_NO_PATTERN = /^YH\d{10}$/;

export function TransferDialog({ open, sourceAccount, onClose, onCompleted }: TransferDialogProps) {
  const dispatch = useAppDispatch();
  const [targetAccountNo, setTargetAccountNo] = useState('');
  const [amount, setAmount] = useState('');
  const [description, setDescription] = useState('');
  const [submitting, setSubmitting] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const reset = () => {
    setTargetAccountNo('');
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
    const accountNo = targetAccountNo.trim().toUpperCase();
    if (!ACCOUNT_NO_PATTERN.test(accountNo)) {
      setError('Hesap numarası YH ile başlayıp 10 rakamla devam etmeli (ör. YH0000000001).');
      return;
    }
    if (accountNo === sourceAccount.accountNo) {
      setError('Kaynak ve hedef hesap aynı olamaz.');
      return;
    }
    const amountError = validateAmount(amount);
    if (amountError) {
      setError(amountError);
      return;
    }

    setSubmitting(true);
    setError(null);
    try {
      const transaction = await dispatch(
        transfer({
          sourceAccountId: sourceAccount.id,
          targetAccountNo: accountNo,
          amount: parseAmount(amount),
          description: description.trim() || null,
        }),
      ).unwrap();
      dispatch(notifySuccess(`Transfer başarılı (${transaction.transactionNo}).`));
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
        <DialogTitle>Transfer</DialogTitle>
        <DialogContent>
          <Stack spacing={2} sx={{ mt: 1 }}>
            <Alert severity="info">
              Gönderen {sourceAccount.accountNo} · Bakiye {formatMoney(sourceAccount.balance, sourceAccount.currency)}
            </Alert>
            {error && <Alert severity="error">{error}</Alert>}
            <TextField
              label="Alıcı hesap no"
              placeholder="YH0000000001"
              value={targetAccountNo}
              onChange={(event) => setTargetAccountNo(event.target.value.toUpperCase())}
              required
              autoFocus
              slotProps={{ htmlInput: { maxLength: 12 } }}
            />
            <TextField
              label="Tutar"
              value={amount}
              onChange={(event) => setAmount(event.target.value)}
              required
              slotProps={{
                input: { endAdornment: <InputAdornment position="end">{sourceAccount.currency}</InputAdornment> },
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
            Gönder
          </Button>
        </DialogActions>
      </form>
    </Dialog>
  );
}
