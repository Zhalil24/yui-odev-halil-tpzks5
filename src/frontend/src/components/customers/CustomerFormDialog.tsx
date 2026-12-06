import { useState, type FormEvent } from 'react';
import { Alert, Button, Dialog, DialogActions, DialogContent, DialogTitle, Stack, TextField } from '@mui/material';
import type { ApiError } from '../../api/apiError';
import type { CreateCustomerRequest, Customer } from '../../types/api';
import { useAppDispatch } from '../../store/hooks';
import { createCustomer } from '../../store/slices/customersSlice';
import { notifySuccess } from '../../store/slices/notificationSlice';

interface CustomerFormDialogProps {
  open: boolean;
  onClose: () => void;
  onCreated: (customer: Customer) => void;
}

const emptyForm: CreateCustomerRequest = { firstName: '', lastName: '', email: '', phoneNumber: '', password: '' };

export function CustomerFormDialog({ open, onClose, onCreated }: CustomerFormDialogProps) {
  const dispatch = useAppDispatch();
  const [form, setForm] = useState<CreateCustomerRequest>(emptyForm);
  const [submitting, setSubmitting] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const update = (field: keyof CreateCustomerRequest) => (value: string) =>
    setForm((current) => ({ ...current, [field]: value }));

  const handleClose = () => {
    setForm(emptyForm);
    setError(null);
    onClose();
  };

  const handleSubmit = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault();
    setSubmitting(true);
    setError(null);
    try {
      const customer = await dispatch(
        createCustomer({ ...form, phoneNumber: form.phoneNumber?.trim() || null }),
      ).unwrap();
      dispatch(notifySuccess('Müşteri oluşturuldu.'));
      setForm(emptyForm);
      onCreated(customer);
    } catch (caught) {
      setError((caught as ApiError).message);
    } finally {
      setSubmitting(false);
    }
  };

  return (
    <Dialog open={open} onClose={handleClose} fullWidth maxWidth="sm">
      <form onSubmit={handleSubmit}>
        <DialogTitle>Yeni müşteri</DialogTitle>
        <DialogContent>
          <Stack spacing={2} sx={{ mt: 1 }}>
            {error && <Alert severity="error">{error}</Alert>}
            <Stack direction={{ xs: 'column', sm: 'row' }} spacing={2}>
              <TextField label="Ad" value={form.firstName} onChange={(e) => update('firstName')(e.target.value)} required fullWidth />
              <TextField label="Soyad" value={form.lastName} onChange={(e) => update('lastName')(e.target.value)} required fullWidth />
            </Stack>
            <TextField label="E-posta" type="email" value={form.email} onChange={(e) => update('email')(e.target.value)} required />
            <TextField label="Telefon" value={form.phoneNumber ?? ''} onChange={(e) => update('phoneNumber')(e.target.value)} placeholder="+90 555 000 0000" />
            <TextField
              label="Giriş şifresi"
              type="password"
              value={form.password}
              onChange={(e) => update('password')(e.target.value)}
              helperText="En az 8 karakter; harf ve rakam içermeli. Müşteri bu şifreyle giriş yapar."
              required
            />
          </Stack>
        </DialogContent>
        <DialogActions>
          <Button onClick={handleClose}>Vazgeç</Button>
          <Button type="submit" variant="contained" loading={submitting}>
            Oluştur
          </Button>
        </DialogActions>
      </form>
    </Dialog>
  );
}
