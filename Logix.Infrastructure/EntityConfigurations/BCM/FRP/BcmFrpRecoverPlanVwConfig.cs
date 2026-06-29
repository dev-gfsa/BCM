using Logix.Domain.BCM.FRP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Logix.Infrastructure.EntityConfigurations.BCM.FRP
{
    public class BcmFrpRecoverPlanVwConfig : IEntityTypeConfiguration<BcmFrpRecoverPlanVw>
    {
        public void Configure(EntityTypeBuilder<BcmFrpRecoverPlanVw> entity)
        {
            entity.ToView("BCM_FRP_RecoverPlanVw");
        }
    }
}