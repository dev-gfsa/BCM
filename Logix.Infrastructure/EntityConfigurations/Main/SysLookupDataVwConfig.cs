using Logix.Domain.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.Main
{
    public class SysLookupDataVwConfig : IEntityTypeConfiguration<SysLookupDataVw>
    {
        public void Configure(EntityTypeBuilder<SysLookupDataVw> entity)
        {
            entity.ToView("Sys_lookup_Data_VW");
        }
    }

}
