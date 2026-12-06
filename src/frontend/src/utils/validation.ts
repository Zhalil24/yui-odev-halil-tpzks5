const MAX_AMOUNT = 1_000_000_000;

/** Same rules as the API: positive, at most 2 decimals, within the single transaction limit. */
export function validateAmount(value: string): string | null {
  if (!value.trim()) return 'Tutar zorunludur.';
  const amount = parseAmount(value);
  if (!Number.isFinite(amount) || amount <= 0) return 'Tutar sıfırdan büyük olmalıdır.';
  if (!/^\d+([.,]\d{1,2})?$/.test(value.trim())) return 'En fazla 2 ondalık basamak girilebilir.';
  if (amount > MAX_AMOUNT) return 'Tek işlem limiti aşıldı.';
  return null;
}

export const parseAmount = (value: string): number => Number(value.trim().replace(',', '.'));
