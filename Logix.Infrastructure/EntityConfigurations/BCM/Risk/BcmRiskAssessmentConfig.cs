using Logix.Domain.BCM.Risk;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.Risk
{
    public class BcmRiskAssessmentConfig : IEntityTypeConfiguration<BcmRiskAssessment>
    {
        public void Configure(EntityTypeBuilder<BcmRiskAssessment> entity)
        {
            entity.HasKey(e => e.Id).HasName("PK__BCM_Risk__3214EC0700D9A550");

            entity.Property(e => e.CreateOn).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");
            entity.Property(e => e.ModifiedOn).HasDefaultValueSql("(getdate())");
        }
    }
}
