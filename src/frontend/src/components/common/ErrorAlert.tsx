import { Alert, Button } from '@mui/material';

interface ErrorAlertProps {
  message: string;
  onRetry?: () => void;
}

export function ErrorAlert({ message, onRetry }: ErrorAlertProps) {
  return (
    <Alert
      severity="error"
      sx={{ mb: 2 }}
      action={onRetry && <Button color="inherit" size="small" onClick={onRetry}>Tekrar dene</Button>}
    >
      {message}
    </Alert>
  );
}
