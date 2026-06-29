using Logix.Domain.BCM.IAP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.IAP
{
    public class BcmIapAuditScheduleAuthorsVwConfig : IEntityTypeConfiguration<BcmIapAuditScheduleAuthorsVw>
    {
        public void Configure(EntityTypeBuilder<BcmIapAuditScheduleAuthorsVw> entity)
        {
            entity.ToView("BCM_IAP_AUDIT_SCHEDULE_AuthorsVw");
        }
    }

}
