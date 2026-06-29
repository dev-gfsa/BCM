using Logix.Domain.BCM.Exercises;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.Exercises
{
    public class BcmEtCallTreeExerciseListAVwConfig : IEntityTypeConfiguration<BcmEtCallTreeExerciseListAVw>
    {
        public void Configure(EntityTypeBuilder<BcmEtCallTreeExerciseListAVw> entity)
        {

            entity.ToView("BCM_ET_Call_Tree_Exercise_List_A_VW");

        }
    }


}
