using Logix.Domain.BCM.MTX;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.MTX
{
    public class BcmMtxOthersResourceMatrixConfig : IEntityTypeConfiguration<BcmMtxOthersResourceMatrix>
    {
        public void Configure(EntityTypeBuilder<BcmMtxOthersResourceMatrix> entity)
        {
            entity.HasKey(e => e.Id).HasName("PK__BCM_MTX___3214EC07D8964BAE");

            entity.Property(e => e.CreateOn).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");
            entity.Property(e => e.ModifiedOn).HasDefaultValueSql("(getdate())");
        }
    }
}