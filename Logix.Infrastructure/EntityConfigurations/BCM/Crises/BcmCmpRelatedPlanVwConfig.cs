using Logix.Domain.BCM.Crises;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Logix.Infrastructure.EntityConfigurations.BCM.Crises
{
    public class BcmCmpRelatedPlanVwConfig : IEntityTypeConfiguration<BcmCmpRelatedPlanVw>
    {
        public void Configure(EntityTypeBuilder<BcmCmpRelatedPlanVw> entity)
        {
            entity.ToView("BCM_CMP_RelatedPlanVw");

        }
    }

}
