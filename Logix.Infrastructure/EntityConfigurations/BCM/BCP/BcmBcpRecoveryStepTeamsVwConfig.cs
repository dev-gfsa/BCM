using Logix.Domain.BCM.BCP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.BCP
{
    public class BcmBcpRecoveryStepTeamsVwConfig : IEntityTypeConfiguration<BcmBcpRecoveryStepTeamsVw> //BcmBcpRecoveryStepTeamsVw 
    {
        public void Configure(EntityTypeBuilder<BcmBcpRecoveryStepTeamsVw> entity)
        {
            entity.ToView("BCM_BCP_RecoveryStepTeamsVw");
        }
    }
}
