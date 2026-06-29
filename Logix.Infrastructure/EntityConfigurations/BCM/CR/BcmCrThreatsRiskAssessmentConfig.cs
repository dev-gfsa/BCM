using Logix.Domain.BCM.BCM_CR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.CR
{
    public class BcmCrThreatsRiskAssessmentConfig : IEntityTypeConfiguration<BcmCrThreatsRiskAssessment>
    {
        public void Configure(EntityTypeBuilder<BcmCrThreatsRiskAssessment> entity)
        {
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getdate())");
        }
    }

}