import { httpClient } from './httpClient';
import type { LoginRequest, LoginResponse } from '../types/api';

export const authApi = {
  login: (request: LoginRequest) =>
    httpClient.post<LoginResponse>('/api/auth/login', request).then((response) => response.data),
};
