using Logix.Domain.BCM.FRP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.FRP

{
    public class BcmFrpRecoveryLocationsVwConfig : IEntityTypeConfiguration<BcmFrpRecoveryLocationsVw>
    {
        public void Configure(EntityTypeBuilder<BcmFrpRecoveryLocationsVw> entity)
        {
            entity.ToView("BCM_FRP_RecoveryLocationsVw");
        }
    }

}