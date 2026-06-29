using Logix.Domain.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.Main
{
    public class SysScreenPermissionVwConfig : IEntityTypeConfiguration<SysScreenPermissionVw>
    {
        public void Configure(EntityTypeBuilder<SysScreenPermissionVw> entity)
        {
            entity.ToView("Sys_SCREEN_PERMISSION_VW");
        }
    }

}
