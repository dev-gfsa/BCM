using Logix.Domain.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.Main
{
    public class SysCurrencyListVwConfig : IEntityTypeConfiguration<SysCurrencyListVw>
    {
        public void Configure(EntityTypeBuilder<SysCurrencyListVw> entity)
        {
            entity.ToView("Sys_Currency_List_VW");

            entity.Property(e => e.Id).ValueGeneratedOnAdd();
        }
    }
}
