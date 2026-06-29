using Logix.Domain.BCM.IAP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.IAP
{
    public class BcmIapAuditPlanFunctionVwConfig : IEntityTypeConfiguration<BcmIapAuditPlanFunctionVw>
    {
        public void Configure(EntityTypeBuilder<BcmIapAuditPlanFunctionVw> entity)
        {
            entity.ToView("BCM_IAP_AuditPlanFunctionVw");
        }
    }

}
