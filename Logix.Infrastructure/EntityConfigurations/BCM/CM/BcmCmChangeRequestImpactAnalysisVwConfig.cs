using Logix.Domain.BCM.CM;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.CM
{
    public class BcmCmChangeRequestImpactAnalysisVwConfig : IEntityTypeConfiguration<BcmCmChangeRequestImpactAnalysisVw>
    {
        public void Configure(EntityTypeBuilder<BcmCmChangeRequestImpactAnalysisVw> entity)
        {
            entity.ToView("BCM_CM_ChangeRequestImpactAnalysis_VW");

        }

    }
}
