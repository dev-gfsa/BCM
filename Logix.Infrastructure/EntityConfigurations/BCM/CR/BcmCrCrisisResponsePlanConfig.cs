using Logix.Domain.BCM.BCM_CR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.CR
{
    public class BcmCrCrisisResponsePlanConfig : IEntityTypeConfiguration<BcmCrCrisisResponsePlan>
    {
        public void Configure(EntityTypeBuilder<BcmCrCrisisResponsePlan> entity)
        {
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getdate())");
        }
    }
}