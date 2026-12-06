import { Link } from 'react-router';
import { Box, Button, Typography } from '@mui/material';

export function NotFoundPage() {
  return (
    <Box sx={{ minHeight: '60vh', display: 'grid', placeItems: 'center', textAlign: 'center' }}>
      <Box>
        <Typography variant="h4">404</Typography>
        <Typography color="text.secondary" sx={{ mb: 2 }}>
          Aradığınız sayfa bulunamadı.
        </Typography>
        <Button component={Link} to="/" variant="contained">
          Panele dön
        </Button>
      </Box>
    </Box>
  );
}
