using Logix.Domain.BCM.FRP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.FRP

{
    public class BcmFrpRecoveryScenariosVwConfig : IEntityTypeConfiguration<BcmFrpRecoveryScenariosVw>
    {
        public void Configure(EntityTypeBuilder<BcmFrpRecoveryScenariosVw> entity)
        {
            entity.ToView("BCM_FRP_RecoveryScenarios_VW");
        }
    }
}