using Logix.Domain.BCM.FRP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Logix.Infrastructure.EntityConfigurations.BCM.FRP
{
    public class BcmFrpRecoveryTeamsVwConfig : IEntityTypeConfiguration<BcmFrpRecoveryTeamsVw>
    {
        public void Configure(EntityTypeBuilder<BcmFrpRecoveryTeamsVw> entity)
        {
            entity.ToView("BCM_FRP_RecoveryTeamsVw");
        }
    }
}