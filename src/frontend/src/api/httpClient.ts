import axios from 'axios';
import { toApiError } from './apiError';

/** Single axios instance used by every API module. */
export const httpClient = axios.create({
  baseURL: import.meta.env.VITE_API_BASE_URL ?? '',
  timeout: 15_000,
  headers: { 'Content-Type': 'application/json' },
});

interface InterceptorOptions {
  /** Returns the current access token (read from the Redux store). */
  getToken: () => string | null;
  /** Called when the API answers 401 for an authenticated request (expired or invalid token). */
  onUnauthorized: () => void;
}

const LOGIN_PATH = '/api/auth/login';

export function setupInterceptors({ getToken, onUnauthorized }: InterceptorOptions): void {
  // Request: attach the bearer token to every call.
  httpClient.interceptors.request.use((config) => {
    const token = getToken();
    if (token) {
      config.headers.Authorization = `Bearer ${token}`;
    }
    return config;
  });

  // Response: turn every failure into an ApiError and end the session on 401.
  httpClient.interceptors.response.use(
    (response) => response,
    (error: unknown) => {
      const apiError = toApiError(error);
      const isLoginRequest = axios.isAxiosError(error) && error.config?.url === LOGIN_PATH;

      if (apiError.status === 401 && !isLoginRequest) {
        onUnauthorized();
      }

      return Promise.reject(apiError);
    },
  );
}
