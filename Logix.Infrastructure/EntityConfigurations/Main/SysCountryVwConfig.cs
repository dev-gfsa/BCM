using Logix.Domain.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.Main
{
    public class SysCountryVwConfig : IEntityTypeConfiguration<SysCountryVw>
    {
        public void Configure(EntityTypeBuilder<SysCountryVw> entity)
        {
            entity.ToView("Sys_Country_VW");

            entity.Property(e => e.Id).ValueGeneratedOnAdd();
        }
    }
}
