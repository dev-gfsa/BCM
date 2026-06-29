using Logix.Domain.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.Main
{
    public class SysExchangeRateVwConfig : IEntityTypeConfiguration<SysExchangeRateVw>
    {
        public void Configure(EntityTypeBuilder<SysExchangeRateVw> entity)
        {
            entity.ToView("Sys_Exchange_Rate_VW");
        }
    }
}
