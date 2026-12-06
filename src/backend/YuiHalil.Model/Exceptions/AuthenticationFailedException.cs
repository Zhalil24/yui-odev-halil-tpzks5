namespace YuiHalil.Model.Exceptions;

public sealed class AuthenticationFailedException(string errorCode, string message) : AppException(errorCode, message);
