using Logix.Domain.WF;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.WF
{
    public class WfDynamicValueConfig : IEntityTypeConfiguration<WfDynamicValue>
    {
        public void Configure(EntityTypeBuilder<WfDynamicValue> entity)
        {
            entity.HasKey(e => e.DynamicValueId)
                .HasName("PK_RE_DynamicValues_1");

            entity.Property(e => e.DynamicValueId).HasDefaultValueSql("(newid())");

            entity.Property(e => e.Id).ValueGeneratedOnAdd();

        }
    }

}

