using Logix.Domain.BCM.MTX;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.MTX
{
    public class BcmMtxCallTreeConfig : IEntityTypeConfiguration<BcmMtxCallTree>
    {
        public void Configure(EntityTypeBuilder<BcmMtxCallTree> entity)
        {
            entity.HasKey(e => e.Id).HasName("PK__BCM_MTX___3214EC07BA1ECB01");

            entity.Property(e => e.CreateOn).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");
            entity.Property(e => e.ModifiedOn).HasDefaultValueSql("(getdate())");
        }
    }
}