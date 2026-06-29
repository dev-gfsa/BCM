using Logix.Domain.BCM.MTX;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.MTX
{
    public class BcmMtxCompetenceMatrixConfig : IEntityTypeConfiguration<BcmMtxCompetenceMatrix>
    {
        public void Configure(EntityTypeBuilder<BcmMtxCompetenceMatrix> entity)
        {
            entity.HasKey(e => e.Id).HasName("PK__BCM_MTX___3214EC07CA01F1DA");

            entity.Property(e => e.CreateOn).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");
            entity.Property(e => e.ModifiedOn).HasDefaultValueSql("(getdate())");
        }
    }
}