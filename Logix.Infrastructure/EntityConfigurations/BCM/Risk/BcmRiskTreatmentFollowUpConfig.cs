using Logix.Domain.BCM.Risk;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.Risk
{
    public class BcmRiskTreatmentFollowUpConfig : IEntityTypeConfiguration<BcmRiskTreatmentFollowUp>
    {
        public void Configure(EntityTypeBuilder<BcmRiskTreatmentFollowUp> entity)
        {
            entity.HasKey(e => e.Id).HasName("PK__BCM_Risk__3214EC07BD8E8F29");

            entity.Property(e => e.CreateOn).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");
            entity.Property(e => e.ModifiedOn).HasDefaultValueSql("(getdate())");
        }
    }
}
