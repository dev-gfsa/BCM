using Logix.Domain.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.Main
{
    public class SysAnnouncementLocationVwConfig : IEntityTypeConfiguration<SysAnnouncementLocationVw>
    {
        public void Configure(EntityTypeBuilder<SysAnnouncementLocationVw> entity)
        {
            entity.ToView("Sys_Announcement_Location_VW");
        }
    }

}
