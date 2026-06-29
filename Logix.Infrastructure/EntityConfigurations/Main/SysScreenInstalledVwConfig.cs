using Logix.Domain.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.Main
{
    public class SysScreenInstalledVwConfig : IEntityTypeConfiguration<SysScreenInstalledVw>
    {
        public void Configure(EntityTypeBuilder<SysScreenInstalledVw> entity)
        {
            entity.ToView("Sys_Screen_Installed_VW");
        }
    }
}
