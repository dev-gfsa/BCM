using Logix.Domain.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.Main
{
    public class MonthDayConfig : IEntityTypeConfiguration<MonthDay>
    {
        public void Configure(EntityTypeBuilder<MonthDay> entity)
        {
        }
    }
}


