using Logix.Domain.BCM.Crises;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Logix.Infrastructure.EntityConfigurations.BCM.Crises
{
    public class BcmCmpQualitativeAssessmentCheckListItemConfig : IEntityTypeConfiguration<BcmCmpQualitativeAssessmentCheckListItem>
    {
        public void Configure(EntityTypeBuilder<BcmCmpQualitativeAssessmentCheckListItem> entity)
        {
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getdate())");

        }
    }

}
