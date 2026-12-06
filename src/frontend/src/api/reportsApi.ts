import { httpClient } from './httpClient';
import { cleanParams } from '../utils/params';
import type { DateRangeQuery, PeriodicReportItem, PeriodicReportQuery, TransactionSummary } from '../types/api';

export const reportsApi = {
  getSummary: (query: DateRangeQuery) =>
    httpClient
      .get<TransactionSummary>('/api/reports/summary', { params: cleanParams(query) })
      .then((response) => response.data),

  getPeriodic: (query: PeriodicReportQuery) =>
    httpClient
      .get<PeriodicReportItem[]>('/api/reports/periodic', { params: cleanParams(query) })
      .then((response) => response.data),
};
