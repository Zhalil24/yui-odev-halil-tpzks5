using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using YuiHalil.Entity.Entities;

namespace YuiHalil.Dal.Configurations;

public sealed class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
{
    public void Configure(EntityTypeBuilder<Transaction> builder)
    {
        builder.ToTable("transactions");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.TransactionNo).HasMaxLength(30).IsRequired();
        builder.Property(x => x.Amount).HasPrecision(19, 4);
        builder.Property(x => x.Description).HasMaxLength(250);
        builder.Property(x => x.FailureReason).HasMaxLength(100);

        builder.HasOne(x => x.SourceAccount).WithMany().HasForeignKey(x => x.SourceAccountId);
        builder.HasOne(x => x.TargetAccount).WithMany().HasForeignKey(x => x.TargetAccountId);
    }
}
