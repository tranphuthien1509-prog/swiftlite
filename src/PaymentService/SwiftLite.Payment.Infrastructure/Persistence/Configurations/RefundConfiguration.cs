using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SwiftLite.Payment.Domain.Entities;

namespace SwiftLite.Payment.Infrastructure.Persistence.Configurations;

public class RefundConfiguration : IEntityTypeConfiguration<Refund>
{
    public void Configure(EntityTypeBuilder<Refund> builder)
    {
        builder.HasKey(r => r.Id);

        builder.Property(r => r.Reason)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(r => r.IdempotencyKey)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasIndex(r => r.IdempotencyKey)
            .IsUnique();

        builder.Property(r => r.Amount)
            .HasPrecision(18, 2);

        builder.Property(r => r.Status)
            .IsRequired();

        builder.HasIndex(r => r.PaymentId);
    }
}