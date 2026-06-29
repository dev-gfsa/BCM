using Logix.Domain.BCM.BCP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.BCP
{
    public class BcmBcpVendorContactVwConfig : IEntityTypeConfiguration<BcmBcpVendorContactVw> //BcmBcpVendorContactVw 
    {
        public void Configure(EntityTypeBuilder<BcmBcpVendorContactVw> entity)
        {
            entity.ToView("BCM_BCP_VendorContactVw");
        }
    }
}
