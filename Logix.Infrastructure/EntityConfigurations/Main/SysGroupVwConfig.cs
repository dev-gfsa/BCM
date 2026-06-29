using Logix.Domain.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.Main
{
    public class SysGroupVwConfig : IEntityTypeConfiguration<SysGroupVw>
    {
        public void Configure(EntityTypeBuilder<SysGroupVw> entity)
        {
            entity.ToView("Sys_Group_VW");
        }
    }

}
