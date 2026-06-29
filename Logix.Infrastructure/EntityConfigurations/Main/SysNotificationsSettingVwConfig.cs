using Logix.Domain.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.Main
{
    public class SysNotificationsSettingVwConfig : IEntityTypeConfiguration<SysNotificationsSettingVw>
    {
        public void Configure(EntityTypeBuilder<SysNotificationsSettingVw> entity)
        {
            entity.ToView("Sys_Notifications_Setting_VW");
        }
    }
}
