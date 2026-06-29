using Logix.Domain.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.Main
{
    public class SysFormVwConfig : IEntityTypeConfiguration<SysFormsVw>
    {
        public void Configure(EntityTypeBuilder<SysFormsVw> entity)
        {
            entity.ToView("Sys_Forms_VW");
        }
    }
}
