using Logix.Domain.BCM.BCA;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCA
{
    public class BcmBcaImprovementActionPlanDetailsVwConfig : IEntityTypeConfiguration<BcmBcaImprovementActionPlanDetailsVw>
    {
        public void Configure(EntityTypeBuilder<BcmBcaImprovementActionPlanDetailsVw> entity)
        {
            entity.ToView("BCM_BCA_ImprovementActionPlanDetailsVw");
        }
    }
}
