namespace YuiHalil.Model.Exceptions;

public sealed class NotFoundException(string errorCode, string message) : AppException(errorCode, message);
