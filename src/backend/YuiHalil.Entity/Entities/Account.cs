using YuiHalil.Entity.Enums;

namespace YuiHalil.Entity.Entities;

public class Account : BaseEntity
{
    public string AccountNo { get; set; } = string.Empty;
    public long CustomerId { get; set; }
    public string Currency { get; set; } = string.Empty;
    public decimal Balance { get; set; }
    public AccountStatus Status { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public Customer Customer { get; set; } = null!;
}
