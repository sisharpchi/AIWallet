using AIWallet.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AIWallet.Infrastructure.Configuration;

public class IncomeConfiguration : IEntityTypeConfiguration<Income>
{
    public void Configure(EntityTypeBuilder<Income> builder)
    {
        builder.ToTable("Incomes");

        builder.HasKey(i => i.Id);

        builder.Property(i => i.Amount)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(i => i.Date)
            .IsRequired();

        builder.Property(i => i.Description)
            .HasMaxLength(200)
            .IsRequired(false);

        builder.Property(i => i.CreatedAt);

        // Relationships
        builder.HasOne(i => i.User)
            .WithMany(u => u.Incomes)
            .HasForeignKey(i => i.UserId);

        builder.HasOne(i => i.Currency)
            .WithMany(c => c.Incomes)
            .HasForeignKey(i => i.CurrencyId);

        builder.HasMany(i => i.Tags)
           .WithMany(t => t.Incomes)
           .UsingEntity<IncomeTag>(
               j => j.HasOne(it => it.Tag).WithMany().HasForeignKey(it => it.TagId),
               j => j.HasOne(it => it.Income).WithMany().HasForeignKey(it => it.IncomeId),
               j => j.ToTable("IncomeTags"));
    }
}
