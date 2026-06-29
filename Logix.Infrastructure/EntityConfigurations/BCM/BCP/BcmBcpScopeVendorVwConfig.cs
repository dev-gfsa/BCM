using Logix.Domain.BCM.BCP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.BCP
{
    public class BcmBcpScopeVendorVwConfig : IEntityTypeConfiguration<BcmBcpScopeVendorVw> //BcmBcpScopeVendorVw 
    {
        public void Configure(EntityTypeBuilder<BcmBcpScopeVendorVw> entity)
        {
            entity.ToView("BCM_BCP_ScopeVendorVw");

        }
    }
}
