using Logix.Domain.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.Main
{
    public class SysPoliciesProceduresVwConfig : IEntityTypeConfiguration<SysPoliciesProceduresVw>
    {
        public void Configure(EntityTypeBuilder<SysPoliciesProceduresVw> entity)
        {
            entity.ToView("Sys_Policies_Procedures_VW");
        }
    }
}
