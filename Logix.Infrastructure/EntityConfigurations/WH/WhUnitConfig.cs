using Logix.Domain.WH;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.WH
{

    public class WhUnitConfig : IEntityTypeConfiguration<WhUnit>
    {
        public void Configure(EntityTypeBuilder<WhUnit> entity)
        {
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");

        }
    }
}
