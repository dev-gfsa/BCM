using Logix.Domain.BCM.Exercises;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.Exercises
{
    public class BcmEtTableTopRecoveryPlanVwConfig : IEntityTypeConfiguration<BcmEtTableTopRecoveryPlanVw>
    {
        public void Configure(EntityTypeBuilder<BcmEtTableTopRecoveryPlanVw> entity)
        {
            entity.ToView("BCM_ET_TableTopRecoveryPlan_VW");

        }
    }


}
