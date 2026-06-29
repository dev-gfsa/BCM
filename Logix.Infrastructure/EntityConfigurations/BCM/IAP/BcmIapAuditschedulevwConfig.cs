using Logix.Domain.BCM.IAP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.IAP
{
    public class BcmIapAuditschedulevwConfig : IEntityTypeConfiguration<BcmIapAuditschedulevw>
    {
        public void Configure(EntityTypeBuilder<BcmIapAuditschedulevw> entity)
        {
            entity.ToView("BCM_IAP_AUDITSCHEDULEVw");
        }
    }

}
