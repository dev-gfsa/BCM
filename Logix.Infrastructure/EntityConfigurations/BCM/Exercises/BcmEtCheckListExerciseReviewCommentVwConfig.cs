using Logix.Domain.BCM.Exercises;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.Exercises
{
    public class BcmEtCheckListExerciseReviewCommentVwConfig : IEntityTypeConfiguration<BcmEtCheckListExerciseReviewCommentVw>
    {
        public void Configure(EntityTypeBuilder<BcmEtCheckListExerciseReviewCommentVw> entity)
        {
            entity.ToView("BCM_ET_CheckListExerciseReviewComment_VW");

        }
    }


}
