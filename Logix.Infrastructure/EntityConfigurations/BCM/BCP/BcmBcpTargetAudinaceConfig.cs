using Logix.Domain.BCM.BCP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.BCP
{
    public class BcmBcpTargetAudinaceConfig : IEntityTypeConfiguration<BcmBcpTargetAudinace> //BcmBcpTargetAudinace 
    {
        public void Configure(EntityTypeBuilder<BcmBcpTargetAudinace> entity)
        {
            entity.HasKey(e => e.Id).HasName("PK__BCM_BCP___3214EC07985A4913");

            entity.Property(e => e.CreateOn).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");
            entity.Property(e => e.ModifiedOn).HasDefaultValueSql("(getdate())");
        }
    }
}
