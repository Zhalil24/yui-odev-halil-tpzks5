import { Alert, Snackbar } from '@mui/material';
import { useAppDispatch, useAppSelector } from '../../store/hooks';
import { hideNotification } from '../../store/slices/notificationSlice';

/** Global snackbar driven by the notification slice. */
export function Notifier() {
  const dispatch = useAppDispatch();
  const { open, message, severity } = useAppSelector((state) => state.notification);
  const close = () => dispatch(hideNotification());

  return (
    <Snackbar open={open} autoHideDuration={4000} onClose={close} anchorOrigin={{ vertical: 'bottom', horizontal: 'right' }}>
      <Alert onClose={close} severity={severity} variant="filled" sx={{ width: '100%' }}>
        {message}
      </Alert>
    </Snackbar>
  );
}
