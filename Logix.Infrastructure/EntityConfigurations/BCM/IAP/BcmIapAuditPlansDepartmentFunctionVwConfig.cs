using Logix.Domain.BCM.IAP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.IAP
{
    public class BcmIapAuditPlansDepartmentFunctionVwConfig : IEntityTypeConfiguration<BcmIapAuditPlansDepartmentFunctionVw>
    {
        public void Configure(EntityTypeBuilder<BcmIapAuditPlansDepartmentFunctionVw> entity)
        {
            entity.ToView("BCM_IAP_AuditPlansDepartmentFunctionVw");
        }
    }

}
