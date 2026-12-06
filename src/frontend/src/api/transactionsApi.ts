import { httpClient } from './httpClient';
import type { CashOperationRequest, Transaction, TransferRequest } from '../types/api';

export const transactionsApi = {
  deposit: (accountId: number, request: CashOperationRequest) =>
    httpClient.post<Transaction>(`/api/accounts/${accountId}/deposits`, request).then((response) => response.data),

  withdraw: (accountId: number, request: CashOperationRequest) =>
    httpClient.post<Transaction>(`/api/accounts/${accountId}/withdrawals`, request).then((response) => response.data),

  transfer: (request: TransferRequest) =>
    httpClient.post<Transaction>('/api/transfers', request).then((response) => response.data),
};
