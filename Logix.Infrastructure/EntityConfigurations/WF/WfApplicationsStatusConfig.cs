using Logix.Domain.WF;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.WF
{
    public class WfApplicationsStatusConfig : IEntityTypeConfiguration<WfApplicationsStatus>
    {
        public void Configure(EntityTypeBuilder<WfApplicationsStatus> entity)
        {
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getutcdate())");


        }
    }

}

