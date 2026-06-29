using Logix.Domain.BCM.IAP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.IAP
{
    public class BcmIapNonConfirmityReportVwConfig : IEntityTypeConfiguration<BcmIapNonConfirmityReportVw>
    {
        public void Configure(EntityTypeBuilder<BcmIapNonConfirmityReportVw> entity)
        {
            entity.ToView("BCM_IAP_Non_confirmity_reportVw");
        }
    }

}
