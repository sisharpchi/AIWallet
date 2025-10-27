using AIWallet.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AIWallet.Infrastructure.Configuration;

public class TransactionLogConfiguration : IEntityTypeConfiguration<TransactionLog>
{
    public void Configure(EntityTypeBuilder<TransactionLog> builder)
    {
        builder.ToTable("TransactionLogs");

        builder.HasKey(t => t.Id);

        builder.Property(t => t.Action)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(t => t.EntityType)
            .HasMaxLength(50);

        builder.Property(t => t.EntityId)
            .IsRequired();

        builder.Property(t => t.Changes);

        builder.Property(t => t.Timestamp);

        // Relationships
        builder.HasOne(t => t.User)
            .WithMany(u => u.TransactionLogs)
            .HasForeignKey(t => t.UserId);

        builder.HasIndex(t => t.Timestamp);
    }
}