using Logix.Domain.BCM.IAP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.IAP
{
    public class BcmIapInternalauditorsVwConfig : IEntityTypeConfiguration<BcmIapInternalauditorsVw>
    {
        public void Configure(EntityTypeBuilder<BcmIapInternalauditorsVw> entity)
        {
            entity.ToView("BCM_IAP_InternalauditorsVw");
        }
    }

}
