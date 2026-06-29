using Logix.Domain.BCM.IAP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.IAP
{
    public class BcmIapNonConfirmityCorrectiveActionsVwConfig : IEntityTypeConfiguration<BcmIapNonConfirmityCorrectiveActionsVw>
    {
        public void Configure(EntityTypeBuilder<BcmIapNonConfirmityCorrectiveActionsVw> entity)
        {
            entity.ToView("BCM_IAP_Non_confirmity_CorrectiveActionsVw");
        }
    }

}
