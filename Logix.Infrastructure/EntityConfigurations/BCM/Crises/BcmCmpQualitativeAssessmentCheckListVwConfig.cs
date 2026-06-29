using Logix.Domain.BCM.Crises;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Logix.Infrastructure.EntityConfigurations.BCM.Crises
{
    public class BcmCmpQualitativeAssessmentCheckListVwConfig : IEntityTypeConfiguration<BcmCmpQualitativeAssessmentCheckListVw>
    {
        public void Configure(EntityTypeBuilder<BcmCmpQualitativeAssessmentCheckListVw> entity)
        {
            entity.ToView("BCM_CMP_QualitativeAssessmentCheckListVW");

        }
    }

}
