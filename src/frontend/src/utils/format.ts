const moneyFormatters = new Map<string, Intl.NumberFormat>();

export function formatMoney(amount: number, currency = 'TRY'): string {
  let formatter = moneyFormatters.get(currency);
  if (!formatter) {
    formatter = new Intl.NumberFormat('tr-TR', { style: 'currency', currency });
    moneyFormatters.set(currency, formatter);
  }
  return formatter.format(amount);
}

const dateTimeFormatter = new Intl.DateTimeFormat('tr-TR', { dateStyle: 'short', timeStyle: 'short' });
const dateFormatter = new Intl.DateTimeFormat('tr-TR', { dateStyle: 'medium' });

export const formatDateTime = (value: string): string => dateTimeFormatter.format(new Date(value));
export const formatDate = (value: string): string => dateFormatter.format(new Date(value));

/** `2026-12-06` (date input) -> start of that day in UTC. */
export const toUtcStartOfDay = (date: string): string => `${date}T00:00:00Z`;

/** `2026-12-06` -> start of the next day in UTC; the API treats `to` as exclusive, the UI as inclusive. */
export function toUtcEndOfDayExclusive(date: string): string {
  const next = new Date(`${date}T00:00:00Z`);
  next.setUTCDate(next.getUTCDate() + 1);
  return next.toISOString();
}
