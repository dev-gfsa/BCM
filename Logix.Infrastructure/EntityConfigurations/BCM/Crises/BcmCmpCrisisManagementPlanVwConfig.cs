using Logix.Domain.BCM.Crises;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.Crises
{
    public class BcmCmpCrisisManagementPlanVwConfig : IEntityTypeConfiguration<BcmCmpCrisisManagementPlanVw>
    {
        public void Configure(EntityTypeBuilder<BcmCmpCrisisManagementPlanVw> entity)
        {
            entity.ToView("BCM_CMP_CrisisManagementPlanVw");

        }
    }

}
