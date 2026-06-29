using Logix.Domain.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.Main
{
    public class SysPropertiesVwConfig : IEntityTypeConfiguration<SysPropertiesVw>
    {
        public void Configure(EntityTypeBuilder<SysPropertiesVw> entity)
        {
            entity.ToView("Sys_Properties_VW");
        }
    }

}
