using Logix.Domain.BCM.Exercises;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.Exercises
{
    public class BcmEtTableTopMethodReviewCommentVwConfig : IEntityTypeConfiguration<BcmEtTableTopMethodReviewCommentVw>
    {
        public void Configure(EntityTypeBuilder<BcmEtTableTopMethodReviewCommentVw> entity)
        {
            entity.ToView("BCM_ET_TableTopMethodReviewCommentVW");

        }
    }


}
