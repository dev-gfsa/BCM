using Logix.Domain.BCM.IAP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.IAP
{
    public class BcmIapNcrauditorsVwConfig : IEntityTypeConfiguration<BcmIapNcrauditorsVw>
    {
        public void Configure(EntityTypeBuilder<BcmIapNcrauditorsVw> entity)
        {
            entity.ToView("BCM_IAP_NCRauditorsVw");
        }
    }

}
