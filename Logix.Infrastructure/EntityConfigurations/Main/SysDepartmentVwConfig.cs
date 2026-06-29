using Logix.Domain.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.Main
{
    public class SysDepartmentVwConfig : IEntityTypeConfiguration<SysDepartmentVw>
    {
        public void Configure(EntityTypeBuilder<SysDepartmentVw> entity)
        {
            entity.ToView("Sys_Department_VW");
        }
    }
}
