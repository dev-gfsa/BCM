using Logix.Domain.BCM.IAP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.IAP
{
    public class BcmIapNcrauditorsClosingVwConfig : IEntityTypeConfiguration<BcmIapNcrauditorsClosingVw>
    {
        public void Configure(EntityTypeBuilder<BcmIapNcrauditorsClosingVw> entity)
        {
            entity.ToView("BCM_IAP_NCRAuditorsClosingVw");
        }
    }

}
