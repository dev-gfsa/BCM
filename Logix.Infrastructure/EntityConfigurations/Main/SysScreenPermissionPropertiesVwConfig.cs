using Logix.Domain.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.Main
{
    public class SysScreenPermissionPropertiesVwConfig : IEntityTypeConfiguration<SysScreenPermissionPropertiesVw>
    {
        public void Configure(EntityTypeBuilder<SysScreenPermissionPropertiesVw> entity)
        {
            entity.ToView("Sys_Screen_Permission_PropertiesVw");
        }
    }

}
