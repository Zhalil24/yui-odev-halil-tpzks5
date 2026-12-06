namespace YuiHalil.Model.Exceptions;

public static class ErrorCodes
{
    public const string CustomerNotFound = "CUSTOMER_NOT_FOUND";
    public const string EmailAlreadyExists = "EMAIL_ALREADY_EXISTS";

    public const string AccountNotFound = "ACCOUNT_NOT_FOUND";
    public const string AccountInactive = "ACCOUNT_INACTIVE";
    public const string UnsupportedCurrency = "UNSUPPORTED_CURRENCY";

    public const string TransactionNotFound = "TRANSACTION_NOT_FOUND";
    public const string ReceiptNotAvailable = "RECEIPT_NOT_AVAILABLE";
    public const string InsufficientBalance = "INSUFFICIENT_BALANCE";
    public const string SameAccountTransfer = "SAME_ACCOUNT_TRANSFER";
    public const string CurrencyMismatch = "CURRENCY_MISMATCH";
    public const string ConcurrentUpdate = "CONCURRENT_UPDATE";

    public const string InvalidCredentials = "INVALID_CREDENTIALS";
    public const string AccessDenied = "ACCESS_DENIED";
}
