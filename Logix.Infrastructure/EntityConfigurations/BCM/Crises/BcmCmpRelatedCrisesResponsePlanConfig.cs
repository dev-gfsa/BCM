using Logix.Domain.BCM.Crises;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Logix.Infrastructure.EntityConfigurations.BCM.Crises
{
    public class BcmCmpRelatedCrisesResponsePlanConfig : IEntityTypeConfiguration<BcmCmpRelatedCrisesResponsePlan>
    {
        public void Configure(EntityTypeBuilder<BcmCmpRelatedCrisesResponsePlan> entity)
        {

            entity.Property(e => e.IsDeleted).HasDefaultValue(false);

        }
    }

}
