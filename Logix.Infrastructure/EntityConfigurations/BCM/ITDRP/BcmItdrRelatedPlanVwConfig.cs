using Logix.Domain.BCM.ITDRP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.ITDRP
{
    public class BcmItdrRelatedPlanVwConfig : IEntityTypeConfiguration<BcmItdrRelatedPlanVw>
    {
        public void Configure(EntityTypeBuilder<BcmItdrRelatedPlanVw> entity)
        {
            entity.ToView("BCM_ITDR_RelatedPlanVw");
        }
    }
}
