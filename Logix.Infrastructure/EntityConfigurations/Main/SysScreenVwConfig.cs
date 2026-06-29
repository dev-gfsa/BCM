using Logix.Domain.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.Main
{
    public class SysScreenVwConfig : IEntityTypeConfiguration<SysScreenVw>
    {
        public void Configure(EntityTypeBuilder<SysScreenVw> entity)
        {
            entity.ToView("Sys_Screen_VW");
        }
    }

}
