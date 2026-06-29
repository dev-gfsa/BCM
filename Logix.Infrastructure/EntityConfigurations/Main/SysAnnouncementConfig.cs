using Logix.Domain.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.Main
{
    public class SysAnnouncementConfig : IEntityTypeConfiguration<SysAnnouncement>
    {
        public void Configure(EntityTypeBuilder<SysAnnouncement> entity)
        {
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getdate())");
        }
    }

}
