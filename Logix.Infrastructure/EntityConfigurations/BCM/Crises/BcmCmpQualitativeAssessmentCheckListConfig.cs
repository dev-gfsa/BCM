using Logix.Domain.BCM.Crises;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Logix.Infrastructure.EntityConfigurations.BCM.Crises
{
    public class BcmCmpQualitativeAssessmentCheckListConfig : IEntityTypeConfiguration<BcmCmpQualitativeAssessmentCheckList>
    {
        public void Configure(EntityTypeBuilder<BcmCmpQualitativeAssessmentCheckList> entity)
        {
            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");

        }
    }

}
