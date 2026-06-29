using Logix.Domain.BCM.Crises;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Logix.Infrastructure.EntityConfigurations.BCM.Crises
{
    public class BcmCmpRelatedCoomuncationPlanConfig : IEntityTypeConfiguration<BcmCmpRelatedComuncationPlan>
    {
        public void Configure(EntityTypeBuilder<BcmCmpRelatedComuncationPlan> entity)
        {
            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");

        }
    }

}
