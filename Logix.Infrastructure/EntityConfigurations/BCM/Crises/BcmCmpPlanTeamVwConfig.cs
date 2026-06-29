using Logix.Domain.BCM.Crises;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.Crises
{
    public class BcmCmpPlanTeamVwConfig : IEntityTypeConfiguration<BcmCmpPlanTeamVw>
    {
        public void Configure(EntityTypeBuilder<BcmCmpPlanTeamVw> entity)
        {
            entity.ToView("BCM_CMP_PlanTeamVw");
        }
    }

}
