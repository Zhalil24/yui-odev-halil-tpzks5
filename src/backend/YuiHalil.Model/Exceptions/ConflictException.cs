namespace YuiHalil.Model.Exceptions;

public sealed class ConflictException(string errorCode, string message) : AppException(errorCode, message);
