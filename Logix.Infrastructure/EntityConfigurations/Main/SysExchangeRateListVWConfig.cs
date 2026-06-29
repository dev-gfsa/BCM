using Logix.Domain.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.Main
{
    public class SysExchangeRateListVWConfig : IEntityTypeConfiguration<SysExchangeRateListVW>
    {
        public void Configure(EntityTypeBuilder<SysExchangeRateListVW> entity)
        {
            entity.ToView("Sys_Exchange_Rate_List_VW");
        }
    }
}
