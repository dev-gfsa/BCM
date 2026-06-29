using Logix.Domain.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.Main
{
    public class SysAnnouncementVwConfig : IEntityTypeConfiguration<SysAnnouncementVw>
    {
        public void Configure(EntityTypeBuilder<SysAnnouncementVw> entity)
        {
            entity.ToView("Sys_Announcement_VW");
        }
    }

}
