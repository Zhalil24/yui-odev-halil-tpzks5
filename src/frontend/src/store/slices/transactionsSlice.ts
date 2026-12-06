import { createSlice, type PayloadAction } from '@reduxjs/toolkit';
import { accountsApi } from '../../api/accountsApi';
import { transactionsApi } from '../../api/transactionsApi';
import { createApiThunk } from '../createApiThunk';
import type {
  AccountTransaction,
  CashOperationRequest,
  PagedResult,
  TransactionHistoryQuery,
  TransferRequest,
} from '../../types/api';
import type { RequestStatus } from '../types';

interface TransactionsState {
  /** Account whose history is in the state. */
  accountId: number | null;
  query: TransactionHistoryQuery;
  history: PagedResult<AccountTransaction> | null;
  historyStatus: RequestStatus;
  historyError: string | null;
}

const defaultQuery: TransactionHistoryQuery = { page: 1, pageSize: 10, sortBy: 'CreatedAt', sortDirection: 'Desc' };

const initialState: TransactionsState = {
  accountId: null,
  query: defaultQuery,
  history: null,
  historyStatus: 'idle',
  historyError: null,
};

export const fetchHistory = createApiThunk(
  'transactions/fetchHistory',
  ({ accountId, query }: { accountId: number; query: TransactionHistoryQuery }) => accountsApi.getHistory(accountId, query),
);

export const deposit = createApiThunk(
  'transactions/deposit',
  ({ accountId, request }: { accountId: number; request: CashOperationRequest }) =>
    transactionsApi.deposit(accountId, request),
);

export const withdraw = createApiThunk(
  'transactions/withdraw',
  ({ accountId, request }: { accountId: number; request: CashOperationRequest }) =>
    transactionsApi.withdraw(accountId, request),
);

export const transfer = createApiThunk('transactions/transfer', (request: TransferRequest) =>
  transactionsApi.transfer(request),
);

const transactionsSlice = createSlice({
  name: 'transactions',
  initialState,
  reducers: {
    /** Starts a fresh history (default filters) for another account. */
    resetHistory: (state, action: PayloadAction<number>) => {
      state.accountId = action.payload;
      state.query = defaultQuery;
      state.history = null;
      state.historyError = null;
    },
    setHistoryQuery: (state, action: PayloadAction<Partial<TransactionHistoryQuery>>) => {
      state.query = { ...state.query, ...action.payload };
    },
  },
  extraReducers: (builder) => {
    builder
      .addCase(fetchHistory.pending, (state) => {
        state.historyStatus = 'loading';
        state.historyError = null;
      })
      .addCase(fetchHistory.fulfilled, (state, action) => {
        // Ignore a late answer that belongs to a previously opened account.
        if (action.meta.arg.accountId === state.accountId) {
          state.historyStatus = 'succeeded';
          state.history = action.payload;
        }
      })
      .addCase(fetchHistory.rejected, (state, action) => {
        state.historyStatus = 'failed';
        state.historyError = action.payload?.message ?? 'İşlem geçmişi yüklenemedi.';
      });
  },
});

export const { resetHistory, setHistoryQuery } = transactionsSlice.actions;
export default transactionsSlice.reducer;
