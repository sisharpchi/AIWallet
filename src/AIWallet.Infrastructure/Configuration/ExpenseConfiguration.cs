using AIWallet.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AIWallet.Infrastructure.Configuration;

public class ExpenseConfiguration : IEntityTypeConfiguration<Expense>
{
    public void Configure(EntityTypeBuilder<Expense> builder)
    {
        builder.ToTable("Expenses");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Amount)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(e => e.Date)
            .IsRequired();

        builder.Property(e => e.Description)
            .HasMaxLength(200)
            .IsRequired(true);

        builder.Property(e => e.CreatedAt);

        // Relationships
        builder.HasOne(e => e.User)
            .WithMany(u => u.Expenses)
            .HasForeignKey(e => e.UserId);

        builder.HasOne(e => e.Category)
            .WithMany(c => c.Expenses)
            .HasForeignKey(e => e.CategoryId);

        builder.HasOne(e => e.Currency)
            .WithMany(c => c.Expenses)
            .HasForeignKey(e => e.CurrencyId);

        builder.HasMany(e => e.Tags)
            .WithMany(t => t.Expenses)
            .UsingEntity<ExpenseTag>(
                j => j.HasOne(et => et.Tag).WithMany().HasForeignKey(et => et.TagId),
                j => j.HasOne(et => et.Expense).WithMany().HasForeignKey(et => et.ExpenseId),
                j => j.ToTable("ExpenseTags"));
    }
}
