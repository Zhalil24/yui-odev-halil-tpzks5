import { httpClient } from './httpClient';
import type { CashOperationRequest, Transaction, TransactionDetail, TransferRequest } from '../types/api';

export const transactionsApi = {
  deposit: (accountId: number, request: CashOperationRequest) =>
    httpClient.post<Transaction>(`/api/accounts/${accountId}/deposits`, request).then((response) => response.data),

  withdraw: (accountId: number, request: CashOperationRequest) =>
    httpClient.post<Transaction>(`/api/accounts/${accountId}/withdrawals`, request).then((response) => response.data),

  transfer: (request: TransferRequest) =>
    httpClient.post<Transaction>('/api/transfers', request).then((response) => response.data),

  getById: (id: number) =>
    httpClient.get<TransactionDetail>(`/api/transactions/${id}`).then((response) => response.data),

  /** The PDF is fetched with axios (not a plain link) so the bearer token is sent by the interceptor. */
  getReceipt: (id: number) =>
    httpClient
      .get<Blob>(`/api/transactions/${id}/receipt`, { responseType: 'blob' })
      .then((response) => response.data),
};
