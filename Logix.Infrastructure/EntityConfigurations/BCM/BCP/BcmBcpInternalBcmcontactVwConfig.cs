using Logix.Domain.BCM.BCP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.BCP
{
    public class BcmBcpInternalBcmcontactVwConfig : IEntityTypeConfiguration<BcmBcpInternalBcmcontactVw> //BcmBcpInternalBcmcontactVw 
    {
        public void Configure(EntityTypeBuilder<BcmBcpInternalBcmcontactVw> entity)
        {
            entity.ToView("BCM_BCP_InternalBCMContactVw");
        }
    }
}
