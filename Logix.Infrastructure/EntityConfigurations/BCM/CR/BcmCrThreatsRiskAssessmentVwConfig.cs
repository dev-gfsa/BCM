
using Logix.Domain.BCM.BCM_CR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.CR
{
    public class BcmCrThreatsRiskAssessmentVwConfig : IEntityTypeConfiguration<BcmCrThreatsRiskAssessmentVw>
    {
        public void Configure(EntityTypeBuilder<BcmCrThreatsRiskAssessmentVw> entity)
        {
            entity.ToView("BCM_CR_Threats_Risk_Assessment_VW");
        }
    }
}