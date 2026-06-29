using Logix.Domain.WH;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.WH
{
    public class WhInventoriesDetaileConfig : IEntityTypeConfiguration<WhInventoriesDetaile>
    {
        public void Configure(EntityTypeBuilder<WhInventoriesDetaile> entity)
        {
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");

        }
    }
}
