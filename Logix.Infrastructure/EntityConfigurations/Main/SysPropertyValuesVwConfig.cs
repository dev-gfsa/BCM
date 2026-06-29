using Logix.Domain.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.Main
{
    public class SysPropertyValuesVwConfig : IEntityTypeConfiguration<SysPropertyValuesVw>
    {
        public void Configure(EntityTypeBuilder<SysPropertyValuesVw> entity)
        {
            entity.ToView("Sys_Property_Values_VW");
        }
    }

}
