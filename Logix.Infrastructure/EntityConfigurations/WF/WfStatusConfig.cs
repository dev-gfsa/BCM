using Logix.Domain.WF;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.WF
{
    public class WfStatusConfig : IEntityTypeConfiguration<WfStatus>
    {
        public void Configure(EntityTypeBuilder<WfStatus> entity)
        {
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getutcdate())");

            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");

        }
    }

}

