import { httpClient } from './httpClient';
import { cleanParams } from '../utils/params';
import type {
  Account,
  AccountStatus,
  AccountTransaction,
  CreateAccountRequest,
  PagedResult,
  TransactionHistoryQuery,
} from '../types/api';

export const accountsApi = {
  getById: (id: number) =>
    httpClient.get<Account>(`/api/accounts/${id}`).then((response) => response.data),

  create: (request: CreateAccountRequest) =>
    httpClient.post<Account>('/api/accounts', request).then((response) => response.data),

  updateStatus: (id: number, status: AccountStatus) =>
    httpClient.patch<Account>(`/api/accounts/${id}/status`, { status }).then((response) => response.data),

  getHistory: (id: number, query: TransactionHistoryQuery) =>
    httpClient
      .get<PagedResult<AccountTransaction>>(`/api/accounts/${id}/transactions`, { params: cleanParams(query) })
      .then((response) => response.data),
};
