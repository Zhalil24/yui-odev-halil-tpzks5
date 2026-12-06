import { StrictMode } from 'react';
import { createRoot } from 'react-dom/client';
import { App } from './App';
import { setupInterceptors } from './api/httpClient';
import { store } from './store';
import { logout } from './store/slices/authSlice';

// The HTTP client does not import the store (that would be a circular dependency);
// the store is plugged in here once, at startup.
setupInterceptors({
  getToken: () => store.getState().auth.token,
  onUnauthorized: () => store.dispatch(logout()),
});

createRoot(document.getElementById('root')!).render(
  <StrictMode>
    <App />
  </StrictMode>,
);
