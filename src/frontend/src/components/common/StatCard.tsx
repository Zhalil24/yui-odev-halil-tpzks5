import type { ReactNode } from 'react';
import { Paper, Typography } from '@mui/material';

interface StatCardProps {
  label: string;
  value: ReactNode;
  hint?: ReactNode;
}

export function StatCard({ label, value, hint }: StatCardProps) {
  return (
    <Paper sx={{ p: 2.5, flex: 1, minWidth: 200 }}>
      <Typography variant="body2" color="text.secondary">
        {label}
      </Typography>
      <Typography variant="h5" component="div" sx={{ mt: 0.5 }}>
        {value}
      </Typography>
      {hint && (
        <Typography variant="caption" component="div" color="text.secondary">
          {hint}
        </Typography>
      )}
    </Paper>
  );
}
