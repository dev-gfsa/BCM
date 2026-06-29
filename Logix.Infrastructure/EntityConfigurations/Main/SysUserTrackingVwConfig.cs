using Logix.Domain.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.Main
{
    public class SysUserTrackingVwConfig : IEntityTypeConfiguration<SysUserTrackingVw>
    {
        public void Configure(EntityTypeBuilder<SysUserTrackingVw> entity)
        {
            entity.ToView("Sys_User_Tracking_VW");
        }
    }

}
