import { createSlice } from '@reduxjs/toolkit';
import { accountsApi } from '../../api/accountsApi';
import { customersApi } from '../../api/customersApi';
import { createApiThunk } from '../createApiThunk';
import type { Account, AccountStatus, CreateAccountRequest } from '../../types/api';
import type { RequestStatus } from '../types';

interface AccountsState {
  /** Customer whose accounts are in `customerAccounts` (avoids showing another customer's list while loading). */
  customerAccountsFor: number | null;
  customerAccounts: Account[];
  customerAccountsStatus: RequestStatus;
  customerAccountsError: string | null;
  selected: Account | null;
  selectedStatus: RequestStatus;
  selectedError: string | null;
}

const initialState: AccountsState = {
  customerAccountsFor: null,
  customerAccounts: [],
  customerAccountsStatus: 'idle',
  customerAccountsError: null,
  selected: null,
  selectedStatus: 'idle',
  selectedError: null,
};

export const fetchCustomerAccounts = createApiThunk('accounts/fetchByCustomer', (customerId: number) =>
  customersApi.getAccounts(customerId),
);

export const fetchAccount = createApiThunk('accounts/fetchById', (id: number) => accountsApi.getById(id));

export const createAccount = createApiThunk('accounts/create', (request: CreateAccountRequest) =>
  accountsApi.create(request),
);

export const updateAccountStatus = createApiThunk(
  'accounts/updateStatus',
  ({ id, status }: { id: number; status: AccountStatus }) => accountsApi.updateStatus(id, status),
);

const replaceAccount = (state: AccountsState, account: Account) => {
  state.customerAccounts = state.customerAccounts.map((item) => (item.id === account.id ? account : item));
  if (state.selected?.id === account.id) {
    state.selected = account;
  }
};

const accountsSlice = createSlice({
  name: 'accounts',
  initialState,
  reducers: {},
  extraReducers: (builder) => {
    builder
      .addCase(fetchCustomerAccounts.pending, (state, action) => {
        state.customerAccountsStatus = 'loading';
        state.customerAccountsError = null;
        if (state.customerAccountsFor !== action.meta.arg) {
          state.customerAccountsFor = action.meta.arg;
          state.customerAccounts = [];
        }
      })
      .addCase(fetchCustomerAccounts.fulfilled, (state, action) => {
        state.customerAccountsStatus = 'succeeded';
        state.customerAccounts = action.payload;
      })
      .addCase(fetchCustomerAccounts.rejected, (state, action) => {
        state.customerAccountsStatus = 'failed';
        state.customerAccountsError = action.payload?.message ?? 'Hesaplar yüklenemedi.';
      })
      .addCase(fetchAccount.pending, (state) => {
        state.selectedStatus = 'loading';
        state.selectedError = null;
      })
      .addCase(fetchAccount.fulfilled, (state, action) => {
        state.selectedStatus = 'succeeded';
        state.selected = action.payload;
      })
      .addCase(fetchAccount.rejected, (state, action) => {
        state.selectedStatus = 'failed';
        state.selectedError = action.payload?.message ?? 'Hesap yüklenemedi.';
      })
      .addCase(createAccount.fulfilled, (state, action) => {
        if (state.customerAccountsFor === action.payload.customerId) {
          state.customerAccounts.push(action.payload);
        }
      })
      .addCase(updateAccountStatus.fulfilled, (state, action) => replaceAccount(state, action.payload));
  },
});

export default accountsSlice.reducer;
