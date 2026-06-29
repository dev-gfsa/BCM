using Logix.Domain.BCM.BCP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.BCP
{
    public class BcmBcpTargetAudinaceVwConfig : IEntityTypeConfiguration<BcmBcpTargetAudinaceVw> //BcmBcpTargetAudinaceVw 
    {
        public void Configure(EntityTypeBuilder<BcmBcpTargetAudinaceVw> entity)
        {
            entity.ToView("BCM_BCP_TargetAudinaceVw");
        }
    }
}
