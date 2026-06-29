using Logix.Domain.BCM.IAP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.IAP
{
    public class BcmIapNonConfirmityClosingNcvwConfig : IEntityTypeConfiguration<BcmIapNonConfirmityClosingNcvw>
    {
        public void Configure(EntityTypeBuilder<BcmIapNonConfirmityClosingNcvw> entity)
        {
            entity.ToView("BCM_IAP_Non_confirmity_ClosingNCVw");
        }
    }

}
