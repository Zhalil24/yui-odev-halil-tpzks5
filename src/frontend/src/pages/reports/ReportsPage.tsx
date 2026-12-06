import { useEffect } from 'react';
import { ToggleButton, ToggleButtonGroup, Typography } from '@mui/material';
import type { ReportPeriod } from '../../types/api';
import { PageHeader } from '../../components/common/PageHeader';
import { LoadingState } from '../../components/common/LoadingState';
import { ErrorAlert } from '../../components/common/ErrorAlert';
import { SummaryCards } from '../../components/reports/SummaryCards';
import { PeriodicChart } from '../../components/reports/PeriodicChart';
import { StatisticsTables } from '../../components/reports/StatisticsTables';
import { useAppDispatch, useAppSelector } from '../../store/hooks';
import { fetchPeriodic, fetchSummary, setReportPeriod } from '../../store/slices/reportsSlice';
import { reportPeriodLabels } from '../../utils/labels';

const periods: ReportPeriod[] = ['Daily', 'Weekly', 'Monthly'];

export function ReportsPage() {
  const dispatch = useAppDispatch();
  const { summary, summaryError, period, periodic, periodicStatus, periodicError } = useAppSelector(
    (state) => state.reports,
  );

  useEffect(() => {
    dispatch(fetchSummary({}));
  }, [dispatch]);

  useEffect(() => {
    dispatch(fetchPeriodic({ period }));
  }, [dispatch, period]);

  return (
    <>
      <PageHeader
        title="Raporlar"
        subtitle="Özet son 30 günü kapsar; grafik seçilen döneme göre gruplanır."
        actions={
          <ToggleButtonGroup
            size="small"
            exclusive
            value={period}
            onChange={(_, value: ReportPeriod | null) => value && dispatch(setReportPeriod(value))}
          >
            {periods.map((item) => (
              <ToggleButton key={item} value={item}>
                {reportPeriodLabels[item]}
              </ToggleButton>
            ))}
          </ToggleButtonGroup>
        }
      />

      {summaryError && <ErrorAlert message={summaryError} onRetry={() => dispatch(fetchSummary({}))} />}
      {summary ? <SummaryCards summary={summary} /> : !summaryError && <LoadingState />}

      {periodicError && <ErrorAlert message={periodicError} onRetry={() => dispatch(fetchPeriodic({ period }))} />}
      {periodicStatus === 'loading' && periodic.length === 0 ? (
        <LoadingState />
      ) : (
        <PeriodicChart items={periodic} period={period} />
      )}

      {summary && (
        <>
          <Typography variant="h6" sx={{ mb: 1.5 }}>
            İstatistikler
          </Typography>
          <StatisticsTables summary={summary} />
        </>
      )}
    </>
  );
}
