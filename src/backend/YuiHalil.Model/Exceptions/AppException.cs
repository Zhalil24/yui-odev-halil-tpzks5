namespace YuiHalil.Model.Exceptions;

/// <summary>
/// Base type for expected application errors. It carries a stable error code for clients
/// and knows nothing about HTTP; the API layer maps each type to a status code.
/// </summary>
public abstract class AppException(string errorCode, string message) : Exception(message)
{
    public string ErrorCode { get; } = errorCode;
}
