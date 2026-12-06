namespace YuiHalil.Model.Exceptions;

public sealed class BusinessRuleException(string errorCode, string message) : AppException(errorCode, message);
