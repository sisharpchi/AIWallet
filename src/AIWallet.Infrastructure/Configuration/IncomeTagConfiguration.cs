using AIWallet.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AIWallet.Infrastructure.Configuration;

public class IncomeTagConfiguration : IEntityTypeConfiguration<IncomeTag>
{
    public void Configure(EntityTypeBuilder<IncomeTag> builder)
    {
        builder.ToTable("IncomeTags");

        builder.HasKey(it => it.Id);

        builder.HasIndex(it => new { it.IncomeId, it.TagId });
    }
}
