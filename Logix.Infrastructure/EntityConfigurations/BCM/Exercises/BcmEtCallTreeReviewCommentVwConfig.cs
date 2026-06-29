using Logix.Domain.BCM.Exercises;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.Exercises
{
    public class BcmEtCallTreeReviewCommentVwConfig : IEntityTypeConfiguration<BcmEtCallTreeReviewCommentVw>
    {
        public void Configure(EntityTypeBuilder<BcmEtCallTreeReviewCommentVw> entity)
        {

            entity.ToView("BCM_ET_CallTreeReviewComment_VW");
        }
    }
}
