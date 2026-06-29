using Logix.Domain.BCM.BCA;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCA
{
    public class BcmBcaImprovementActionPlanReviewersVwConfig : IEntityTypeConfiguration<BcmBcaImprovementActionPlanReviewersVw>
    {
        public void Configure(EntityTypeBuilder<BcmBcaImprovementActionPlanReviewersVw> entity)
        {
            entity.ToView("BCM_BCA_ImprovementActionPlanReviewersVw");
        }
    }
}
