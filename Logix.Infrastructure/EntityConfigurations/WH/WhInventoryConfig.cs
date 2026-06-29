using Logix.Domain.WH;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.WH
{
    public class WhInventoryConfig : IEntityTypeConfiguration<WhInventory>
    {
        public void Configure(EntityTypeBuilder<WhInventory> entity)
        {
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.StatusId).HasDefaultValueSql("((1))");

        }
    }
}
