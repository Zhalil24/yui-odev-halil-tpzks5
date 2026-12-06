import axios from 'axios';

/** Normalized error used everywhere in the UI, built from the backend's RFC 7807 problem details. */
export interface ApiError {
  status: number;
  message: string;
  errorCode?: string;
  fieldErrors?: Record<string, string[]>;
}

interface ProblemDetails {
  title?: string;
  detail?: string;
  status?: number;
  errorCode?: string;
  errors?: Record<string, string[]>;
}

// Turkish messages for the stable error codes returned by the API.
const errorCodeMessages: Record<string, string> = {
  INVALID_CREDENTIALS: 'E-posta veya şifre hatalı.',
  ACCESS_DENIED: 'Bu işlem için yetkiniz yok.',
  CUSTOMER_NOT_FOUND: 'Müşteri bulunamadı.',
  ACCOUNT_NOT_FOUND: 'Hesap bulunamadı.',
  TRANSACTION_NOT_FOUND: 'İşlem bulunamadı.',
  EMAIL_ALREADY_EXISTS: 'Bu e-posta adresi zaten kayıtlı.',
  INSUFFICIENT_BALANCE: 'Yetersiz bakiye.',
  ACCOUNT_INACTIVE: 'Hesap pasif durumda.',
  SAME_ACCOUNT_TRANSFER: 'Kaynak ve hedef hesap aynı olamaz.',
  CURRENCY_MISMATCH: 'Farklı para birimindeki hesaplar arasında transfer yapılamaz.',
  UNSUPPORTED_CURRENCY: 'Bu para birimi desteklenmiyor.',
  CONCURRENT_UPDATE: 'Hesap aynı anda güncellendi, lütfen tekrar deneyin.',
};

function defaultMessage(status: number): string {
  if (status === 401) return 'Oturumunuz sona erdi, lütfen tekrar giriş yapın.';
  if (status === 403) return 'Bu işlem için yetkiniz yok.';
  if (status === 404) return 'Kayıt bulunamadı.';
  if (status === 429) return 'Çok fazla deneme yaptınız, lütfen biraz bekleyin.';
  if (status >= 500) return 'Sunucuda beklenmeyen bir hata oluştu.';
  return 'İstek tamamlanamadı.';
}

export function isApiError(value: unknown): value is ApiError {
  return (
    typeof value === 'object' &&
    value !== null &&
    !(value instanceof Error) &&
    'status' in value &&
    'message' in value
  );
}

export function toApiError(error: unknown): ApiError {
  if (isApiError(error)) {
    return error;
  }

  if (axios.isAxiosError<ProblemDetails>(error)) {
    if (!error.response) {
      return { status: 0, message: 'Sunucuya ulaşılamadı. Bağlantınızı kontrol edin.' };
    }

    const { status, data } = error.response;
    const errorCode = data?.errorCode;
    const fieldErrors = data?.errors;
    const firstFieldError = fieldErrors ? Object.values(fieldErrors).flat()[0] : undefined;

    return {
      status,
      errorCode,
      fieldErrors,
      message:
        (errorCode ? errorCodeMessages[errorCode] : undefined) ??
        firstFieldError ??
        data?.detail ??
        defaultMessage(status),
    };
  }

  return {
    status: 0,
    message: error instanceof Error ? error.message : 'Beklenmeyen bir hata oluştu.',
  };
}
