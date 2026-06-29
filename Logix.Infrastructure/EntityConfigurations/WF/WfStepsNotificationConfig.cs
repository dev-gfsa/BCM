using Logix.Domain.WF;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.WF
{
    public class WfStepsNotificationConfig : IEntityTypeConfiguration<WfStepsNotification>
    {
        public void Configure(EntityTypeBuilder<WfStepsNotification> entity)
        {
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getutcdate())");

            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");

        }
    }

}

