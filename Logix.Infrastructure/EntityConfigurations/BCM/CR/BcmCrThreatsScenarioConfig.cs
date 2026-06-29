using Logix.Domain.BCM.BCM_CR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.CR
{
    public class BcmCrThreatsScenarioConfig : IEntityTypeConfiguration<BcmCrThreatsScenario>
    {
        public void Configure(EntityTypeBuilder<BcmCrThreatsScenario> entity)
        {
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getdate())");
        }
    }
}