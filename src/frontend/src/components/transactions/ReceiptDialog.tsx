import { useEffect, useState } from 'react';
import { Alert, Box, Button, CircularProgress, Dialog, DialogActions, DialogContent, DialogTitle } from '@mui/material';
import DownloadIcon from '@mui/icons-material/Download';
import { transactionsApi } from '../../api/transactionsApi';
import type { ApiError } from '../../api/apiError';
import { downloadBlob, receiptFileName } from '../../utils/download';

interface ReceiptDialogProps {
  /** Transaction whose receipt is shown; null closes the dialog. */
  transaction: { id: number; transactionNo: string } | null;
  onClose: () => void;
}

/**
 * Shows the PDF receipt in an embedded viewer. The file is not stored in Redux on purpose:
 * a Blob is not serializable and is only needed while the dialog is open.
 */
export function ReceiptDialog({ transaction, onClose }: ReceiptDialogProps) {
  const [blob, setBlob] = useState<Blob | null>(null);
  const [objectUrl, setObjectUrl] = useState<string | null>(null);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    if (!transaction) {
      return;
    }

    let cancelled = false;
    let url: string | null = null;
    setBlob(null);
    setObjectUrl(null);
    setError(null);

    transactionsApi
      .getReceipt(transaction.id)
      .then((pdf) => {
        if (cancelled) return;
        url = URL.createObjectURL(pdf);
        setBlob(pdf);
        setObjectUrl(url);
      })
      .catch((caught: ApiError) => {
        if (!cancelled) setError(caught.message);
      });

    // Release the in-memory PDF when the dialog closes or another receipt is opened.
    return () => {
      cancelled = true;
      if (url) URL.revokeObjectURL(url);
    };
  }, [transaction]);

  return (
    <Dialog open={transaction !== null} onClose={onClose} fullWidth maxWidth="md">
      <DialogTitle>Dekont {transaction?.transactionNo}</DialogTitle>
      <DialogContent dividers sx={{ p: 0, height: '75vh' }}>
        {error && <Alert severity="error" sx={{ m: 2 }}>{error}</Alert>}
        {!error && !objectUrl && (
          <Box sx={{ height: '100%', display: 'grid', placeItems: 'center' }}>
            <CircularProgress />
          </Box>
        )}
        {objectUrl && (
          <Box component="iframe" src={objectUrl} title="Dekont" sx={{ width: '100%', height: '100%', border: 0 }} />
        )}
      </DialogContent>
      <DialogActions>
        <Button onClick={onClose}>Kapat</Button>
        <Button
          variant="contained"
          startIcon={<DownloadIcon />}
          disabled={!blob || !transaction}
          onClick={() => blob && transaction && downloadBlob(blob, receiptFileName(transaction.transactionNo))}
        >
          İndir
        </Button>
      </DialogActions>
    </Dialog>
  );
}
