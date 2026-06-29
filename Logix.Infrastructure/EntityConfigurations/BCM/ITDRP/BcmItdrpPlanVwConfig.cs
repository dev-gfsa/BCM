using Logix.Domain.BCM.ITDRP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.ITDRP
{
    public class BcmItdrpPlanVwConfig : IEntityTypeConfiguration<BcmItdrpPlanVw>
    {
        public void Configure(EntityTypeBuilder<BcmItdrpPlanVw> entity)
        {
            entity.ToView("BCM_ITDRP_PlanVw");
        }
    }
}
