namespace YuiHalil.Model.Exceptions;

public sealed class ForbiddenException(string errorCode, string message) : AppException(errorCode, message);
