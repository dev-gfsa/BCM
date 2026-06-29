using Logix.Domain.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.Main
{
    public class SysVatGroupVwConfig : IEntityTypeConfiguration<SysVatGroupVw>
    {
        public void Configure(EntityTypeBuilder<SysVatGroupVw> entity)
        {
            entity.ToView("Sys_VAT_Group_VW");
        }
    }
}
