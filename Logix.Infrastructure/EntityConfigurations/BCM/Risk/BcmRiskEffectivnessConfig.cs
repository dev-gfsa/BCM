using Logix.Domain.BCM.Risk;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.Risk
{
    public class BcmRiskEffectivnessConfig : IEntityTypeConfiguration<BcmRiskEffectivness>
    {
        public void Configure(EntityTypeBuilder<BcmRiskEffectivness> entity)
        {
            entity.HasKey(e => e.Id).HasName("PK__BCM_Risk__3214EC07EA97F172");

            entity.Property(e => e.CreateOn).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");
            entity.Property(e => e.ModifiedOn).HasDefaultValueSql("(getdate())");
        }
    }
}
