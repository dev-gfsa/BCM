using Logix.Domain.BCM.IAP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.IAP
{
    public class BcmIapAuditTrainingAttendVwConfig : IEntityTypeConfiguration<BcmIapAuditTrainingAttendVw>
    {
        public void Configure(EntityTypeBuilder<BcmIapAuditTrainingAttendVw> entity)
        {
            entity.ToView("BCM_IAP_Audit_Training_AttendVw");
        }
    }

}
