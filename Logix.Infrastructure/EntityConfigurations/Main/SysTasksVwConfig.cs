using Logix.Domain.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.Main
{
    public class SysTasksVwConfig : IEntityTypeConfiguration<SysTasksVw>
    {
        public void Configure(EntityTypeBuilder<SysTasksVw> entity)
        {
            entity.ToView("Sys_Tasks_VW");
        }
    }

}
