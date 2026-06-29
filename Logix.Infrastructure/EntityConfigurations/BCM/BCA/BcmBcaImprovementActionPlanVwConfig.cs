using Logix.Domain.BCM.BCA;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCA
{
    public class BcmBcaImprovementActionPlanVwConfig : IEntityTypeConfiguration<BcmBcaImprovementActionPlanVw>
    {
        public void Configure(EntityTypeBuilder<BcmBcaImprovementActionPlanVw> entity)
        {
            entity.ToView("BCM_BCA_ImprovementActionPlanVw");
        }
    }
}
