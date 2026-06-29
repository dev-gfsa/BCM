using Logix.Domain.WH;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.WH
{
    public class WhTransactionsTypeConfig : IEntityTypeConfiguration<WhTransactionsType>
    {
        public void Configure(EntityTypeBuilder<WhTransactionsType> entity)
        {
            entity.HasKey(e => e.Id).HasName("PK_WH_Transactions");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");

        }
    }
}
