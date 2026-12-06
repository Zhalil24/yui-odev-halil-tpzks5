using YuiHalil.Entity.Enums;

namespace YuiHalil.Entity.Entities;

public class User : BaseEntity
{
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public long? CustomerId { get; set; }

    public Customer? Customer { get; set; }
}
