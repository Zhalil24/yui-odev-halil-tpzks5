namespace YuiHalil.Bll.Security;

/// <summary>The authenticated caller. Implemented by the API layer from the JWT claims.</summary>
public interface ICurrentUser
{
    long? UserId { get; }
    long? CustomerId { get; }
    bool IsAdmin { get; }
}
