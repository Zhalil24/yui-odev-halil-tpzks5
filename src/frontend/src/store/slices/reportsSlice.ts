import { createSlice, type PayloadAction } from '@reduxjs/toolkit';
import { reportsApi } from '../../api/reportsApi';
import { createApiThunk } from '../createApiThunk';
import type { DateRangeQuery, PeriodicReportItem, PeriodicReportQuery, ReportPeriod, TransactionSummary } from '../../types/api';
import type { RequestStatus } from '../types';

interface ReportsState {
  summary: TransactionSummary | null;
  summaryStatus: RequestStatus;
  summaryError: string | null;
  period: ReportPeriod;
  periodic: PeriodicReportItem[];
  periodicStatus: RequestStatus;
  periodicError: string | null;
}

const initialState: ReportsState = {
  summary: null,
  summaryStatus: 'idle',
  summaryError: null,
  period: 'Daily',
  periodic: [],
  periodicStatus: 'idle',
  periodicError: null,
};

export const fetchSummary = createApiThunk('reports/fetchSummary', (query: DateRangeQuery) => reportsApi.getSummary(query));

export const fetchPeriodic = createApiThunk('reports/fetchPeriodic', (query: PeriodicReportQuery) =>
  reportsApi.getPeriodic(query),
);

const reportsSlice = createSlice({
  name: 'reports',
  initialState,
  reducers: {
    setReportPeriod: (state, action: PayloadAction<ReportPeriod>) => {
      state.period = action.payload;
    },
  },
  extraReducers: (builder) => {
    builder
      .addCase(fetchSummary.pending, (state) => {
        state.summaryStatus = 'loading';
        state.summaryError = null;
      })
      .addCase(fetchSummary.fulfilled, (state, action) => {
        state.summaryStatus = 'succeeded';
        state.summary = action.payload;
      })
      .addCase(fetchSummary.rejected, (state, action) => {
        state.summaryStatus = 'failed';
        state.summaryError = action.payload?.message ?? 'Özet rapor yüklenemedi.';
      })
      .addCase(fetchPeriodic.pending, (state) => {
        state.periodicStatus = 'loading';
        state.periodicError = null;
      })
      .addCase(fetchPeriodic.fulfilled, (state, action) => {
        state.periodicStatus = 'succeeded';
        state.periodic = action.payload;
      })
      .addCase(fetchPeriodic.rejected, (state, action) => {
        state.periodicStatus = 'failed';
        state.periodicError = action.payload?.message ?? 'Dönemsel rapor yüklenemedi.';
      });
  },
});

export const { setReportPeriod } = reportsSlice.actions;
export default reportsSlice.reducer;
