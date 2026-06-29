using Logix.Domain.BCM.BCA;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCA
{
    public class BcmBcaImprovementActionPlanPrepareVwConfig : IEntityTypeConfiguration<BcmBcaImprovementActionPlanPrepareVw>
    {
        public void Configure(EntityTypeBuilder<BcmBcaImprovementActionPlanPrepareVw> entity)
        {
            entity.ToView("BCM_BCA_ImprovementActionPlanPrepareVw");
        }
    }
}
