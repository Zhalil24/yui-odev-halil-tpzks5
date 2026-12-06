import { CssBaseline, ThemeProvider } from '@mui/material';
import { Provider } from 'react-redux';
import { BrowserRouter } from 'react-router';
import { theme } from './theme';
import { store } from './store';
import { AppRoutes } from './routes/AppRoutes';
import { Notifier } from './components/common/Notifier';

export function App() {
  return (
    <Provider store={store}>
      <ThemeProvider theme={theme}>
        <CssBaseline />
        <BrowserRouter>
          <AppRoutes />
        </BrowserRouter>
        <Notifier />
      </ThemeProvider>
    </Provider>
  );
}
