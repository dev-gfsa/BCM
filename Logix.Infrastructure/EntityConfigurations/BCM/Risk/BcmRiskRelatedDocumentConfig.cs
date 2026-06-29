using Logix.Domain.BCM.Risk;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.Risk
{
    public class BcmRiskRelatedDocumentConfig : IEntityTypeConfiguration<BcmRiskRelatedDocument>
    {
        public void Configure(EntityTypeBuilder<BcmRiskRelatedDocument> entity)
        {
            entity.HasKey(e => e.Id).HasName("PK__BCM_Risk__3214EC07634C5AB8");

            entity.Property(e => e.CreateOn).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");
            entity.Property(e => e.ModifiedOn).HasDefaultValueSql("(getdate())");

        }
    }
}
