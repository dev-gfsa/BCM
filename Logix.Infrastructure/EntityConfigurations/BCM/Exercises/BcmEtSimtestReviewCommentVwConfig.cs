using Logix.Domain.BCM.Exercises;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.Exercises
{
    public class BcmEtSimtestReviewCommentVwConfig : IEntityTypeConfiguration<BcmEtSimtestReviewCommentVw>
    {
        public void Configure(EntityTypeBuilder<BcmEtSimtestReviewCommentVw> entity)
        {
            entity.ToView("BCM_ET_SimtestReviewComment_VW");

        }
    }


}
