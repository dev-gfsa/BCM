using Logix.Domain.BCM.CM;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.CM
{
    public class BcmCmActionPlanDetailsVwConfig : IEntityTypeConfiguration<BcmCmActionPlanDetailsVw>
    {
        public void Configure(EntityTypeBuilder<BcmCmActionPlanDetailsVw> entity)
        {
            entity.ToView("BCM_CM_ActionPlanDetails_VW");
        }

    }

}
