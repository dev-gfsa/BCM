using Logix.Domain.BCM.BCP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.BCP
{
    public class BcmBcpRecoveryActivityStepsVwConfig : IEntityTypeConfiguration<BcmBcpRecoveryActivityStepsVw> //BcmBcpRecoveryActivityStepsVw 
    {
        public void Configure(EntityTypeBuilder<BcmBcpRecoveryActivityStepsVw> entity)
        {
            entity.ToView("BCM_BCP_RecoveryActivityStepsVw");
        }
    }
}
