using Logix.Domain.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.Main
{
    public class SysLicenseVwConfig : IEntityTypeConfiguration<SysLicensesVw>
    {
        public void Configure(EntityTypeBuilder<SysLicensesVw> entity)
        {
            entity.ToView("Sys_Licenses_VW");
        }
    }
}
