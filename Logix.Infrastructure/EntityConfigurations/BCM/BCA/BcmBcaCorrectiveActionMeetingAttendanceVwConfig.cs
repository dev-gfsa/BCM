using Logix.Domain.BCM.BCA;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCA
{
    public class BcmBcaCorrectiveActionMeetingAttendanceVwConfig : IEntityTypeConfiguration<BcmBcaCorrectiveActionMeetingAttendanceVw>
    {
        public void Configure(EntityTypeBuilder<BcmBcaCorrectiveActionMeetingAttendanceVw> entity)
        {
            entity.ToView("BCM_BCA_CorrectiveActionMeetingAttendanceVw");
        }
    }
}
