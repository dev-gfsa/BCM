using Logix.Domain.BCM.IAP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.IAP
{
    public class BcmIapAuditPlanDepartmentVwConfig : IEntityTypeConfiguration<BcmIapAuditPlanDepartmentVw>
    {
        public void Configure(EntityTypeBuilder<BcmIapAuditPlanDepartmentVw> entity)
        {
            entity.ToView("BCM_IAP_AuditPlanDepartmentVw");
        }
    }

}
