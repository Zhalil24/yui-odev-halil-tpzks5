import { httpClient } from './httpClient';
import { cleanParams } from '../utils/params';
import type { Account, CreateCustomerRequest, Customer, CustomerListQuery, PagedResult } from '../types/api';

export const customersApi = {
  getList: (query: CustomerListQuery) =>
    httpClient
      .get<PagedResult<Customer>>('/api/customers', { params: cleanParams(query) })
      .then((response) => response.data),

  getById: (id: number) =>
    httpClient.get<Customer>(`/api/customers/${id}`).then((response) => response.data),

  create: (request: CreateCustomerRequest) =>
    httpClient.post<Customer>('/api/customers', request).then((response) => response.data),

  getAccounts: (customerId: number) =>
    httpClient.get<Account[]>(`/api/customers/${customerId}/accounts`).then((response) => response.data),
};
