using Logix.Domain.BCM.Exercises;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.Exercises
{
    public class BcmEtCallTreeExerciseListBVwConfig : IEntityTypeConfiguration<BcmEtCallTreeExerciseListBVw>
    {
        public void Configure(EntityTypeBuilder<BcmEtCallTreeExerciseListBVw> entity)
        {

            entity.ToView("BCM_ET_CallTree_ExerciseList_B_VW");
        }
    }
}
