using Logix.Domain.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.Main
{
    public class SysNotificationConfig : IEntityTypeConfiguration<SysNotification>
    {
        public void Configure(EntityTypeBuilder<SysNotification> entity)
        {
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getdate())");

            entity.Property(e => e.IsRead).HasDefaultValueSql("((0))");
        }
    }

}
