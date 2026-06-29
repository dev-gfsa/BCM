using Logix.Domain.BCM.BCP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.BCP
{
    public class BcmBcpRecoveryActivityPlansVwConfig : IEntityTypeConfiguration<BcmBcpRecoveryActivityPlansVw> //BcmBcpRecoveryActivityPlansVw 
    {
        public void Configure(EntityTypeBuilder<BcmBcpRecoveryActivityPlansVw> entity)
        {
            entity.ToView("BCM_BCP_RecoveryActivityPlansVw");
        }
    }
}
