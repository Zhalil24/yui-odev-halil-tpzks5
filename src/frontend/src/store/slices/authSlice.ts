import { createSlice } from '@reduxjs/toolkit';
import { authApi } from '../../api/authApi';
import { createApiThunk } from '../createApiThunk';
import { loadSession } from '../../utils/sessionStorage';
import type { LoginRequest, UserRole } from '../../types/api';
import type { RequestStatus } from '../types';
import type { RootState } from '../index';

interface AuthState {
  token: string | null;
  role: UserRole | null;
  customerId: number | null;
  email: string | null;
  expiresAt: string | null;
  status: RequestStatus;
  error: string | null;
}

const session = loadSession();

const initialState: AuthState = {
  token: session?.token ?? null,
  role: session?.role ?? null,
  customerId: session?.customerId ?? null,
  email: session?.email ?? null,
  expiresAt: session?.expiresAt ?? null,
  status: 'idle',
  error: null,
};

export const login = createApiThunk('auth/login', async (request: LoginRequest) => {
  const response = await authApi.login(request);
  return { ...response, email: request.email.trim().toLowerCase() };
});

const authSlice = createSlice({
  name: 'auth',
  initialState,
  reducers: {
    logout: () => ({
      token: null,
      role: null,
      customerId: null,
      email: null,
      expiresAt: null,
      status: 'idle' as RequestStatus,
      error: null,
    }),
  },
  extraReducers: (builder) => {
    builder
      .addCase(login.pending, (state) => {
        state.status = 'loading';
        state.error = null;
      })
      .addCase(login.fulfilled, (state, action) => {
        state.status = 'succeeded';
        state.token = action.payload.accessToken;
        state.role = action.payload.role;
        state.customerId = action.payload.customerId;
        state.email = action.payload.email;
        state.expiresAt = action.payload.expiresAt;
      })
      .addCase(login.rejected, (state, action) => {
        state.status = 'failed';
        state.error = action.payload?.message ?? 'Giriş yapılamadı.';
      });
  },
});

export const { logout } = authSlice.actions;
export default authSlice.reducer;

export const selectIsAuthenticated = (state: RootState): boolean => state.auth.token !== null;
export const selectIsAdmin = (state: RootState): boolean => state.auth.role === 'Admin';
