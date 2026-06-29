using Logix.Domain.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.Main
{
    public class SysSettingExportVwConfig : IEntityTypeConfiguration<SysSettingExportVw>
    {
        public void Configure(EntityTypeBuilder<SysSettingExportVw> entity)
        {
            entity.ToView("Sys_Setting_Export_VW");
        }
    }


}
