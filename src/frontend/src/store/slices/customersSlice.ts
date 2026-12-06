import { createSlice, type PayloadAction } from '@reduxjs/toolkit';
import { customersApi } from '../../api/customersApi';
import { createApiThunk } from '../createApiThunk';
import type { CreateCustomerRequest, Customer, CustomerListQuery, PagedResult } from '../../types/api';
import type { RequestStatus } from '../types';

interface CustomersState {
  query: CustomerListQuery;
  list: PagedResult<Customer> | null;
  listStatus: RequestStatus;
  listError: string | null;
  selected: Customer | null;
  selectedStatus: RequestStatus;
  selectedError: string | null;
}

const initialState: CustomersState = {
  query: { page: 1, pageSize: 10, search: '' },
  list: null,
  listStatus: 'idle',
  listError: null,
  selected: null,
  selectedStatus: 'idle',
  selectedError: null,
};

export const fetchCustomers = createApiThunk('customers/fetchList', (query: CustomerListQuery) =>
  customersApi.getList(query),
);

export const fetchCustomer = createApiThunk('customers/fetchById', (id: number) => customersApi.getById(id));

export const createCustomer = createApiThunk('customers/create', (request: CreateCustomerRequest) =>
  customersApi.create(request),
);

const customersSlice = createSlice({
  name: 'customers',
  initialState,
  reducers: {
    setCustomerQuery: (state, action: PayloadAction<Partial<CustomerListQuery>>) => {
      state.query = { ...state.query, ...action.payload };
    },
  },
  extraReducers: (builder) => {
    builder
      .addCase(fetchCustomers.pending, (state) => {
        state.listStatus = 'loading';
        state.listError = null;
      })
      .addCase(fetchCustomers.fulfilled, (state, action) => {
        state.listStatus = 'succeeded';
        state.list = action.payload;
      })
      .addCase(fetchCustomers.rejected, (state, action) => {
        state.listStatus = 'failed';
        state.listError = action.payload?.message ?? 'Müşteriler yüklenemedi.';
      })
      .addCase(fetchCustomer.pending, (state) => {
        state.selectedStatus = 'loading';
        state.selectedError = null;
      })
      .addCase(fetchCustomer.fulfilled, (state, action) => {
        state.selectedStatus = 'succeeded';
        state.selected = action.payload;
      })
      .addCase(fetchCustomer.rejected, (state, action) => {
        state.selectedStatus = 'failed';
        state.selectedError = action.payload?.message ?? 'Müşteri yüklenemedi.';
      });
  },
});

export const { setCustomerQuery } = customersSlice.actions;
export default customersSlice.reducer;
