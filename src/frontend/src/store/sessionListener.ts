import { createListenerMiddleware } from '@reduxjs/toolkit';
import { login, logout } from './slices/authSlice';
import { clearSession, saveSession } from '../utils/sessionStorage';

/**
 * Keeps reducers pure: persisting the session to localStorage is a side effect,
 * so it lives in a listener that reacts to login/logout actions.
 */
export const sessionListener = createListenerMiddleware();

sessionListener.startListening({
  actionCreator: login.fulfilled,
  effect: (action) => {
    saveSession({
      token: action.payload.accessToken,
      role: action.payload.role,
      customerId: action.payload.customerId,
      email: action.payload.email,
      expiresAt: action.payload.expiresAt,
    });
  },
});

sessionListener.startListening({
  actionCreator: logout,
  effect: () => clearSession(),
});
