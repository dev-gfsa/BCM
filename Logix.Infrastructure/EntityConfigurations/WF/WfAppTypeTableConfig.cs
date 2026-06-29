using Logix.Domain.WF;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.WF
{
    public class WfAppTypeTableConfig : IEntityTypeConfiguration<WfAppTypeTable>
    {
        public void Configure(EntityTypeBuilder<WfAppTypeTable> entity)
        {
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");
        }
    }

}

