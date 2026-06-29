using Logix.Domain.BCM.MTX;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.MTX
{
    public class BcmMtxCommunicationMatrixConfig : IEntityTypeConfiguration<BcmMtxCommunicationMatrix>
    {
        public void Configure(EntityTypeBuilder<BcmMtxCommunicationMatrix> entity)
        {
            entity.HasKey(e => e.Id).HasName("PK__BCM_MTX___3214EC07C3840535");
            entity.Property(e => e.CreateOn).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");
            entity.Property(e => e.ModifiedOn).HasDefaultValueSql("(getdate())");
        }
    }
}