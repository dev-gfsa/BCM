using Logix.Domain.BCM.BCA;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCA
{
    public class BcmBcaCorrectiveActionProgressReportVwConfig : IEntityTypeConfiguration<BcmBcaCorrectiveActionProgressReportVw>
    {
        public void Configure(EntityTypeBuilder<BcmBcaCorrectiveActionProgressReportVw> entity)
        {
            entity.ToView("BCM_BCA_CorrectiveActionProgressReportVw");
        }
    }
}
