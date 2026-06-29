using Logix.Domain.BCM.Exercises;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.Exercises
{
    public class BcmEtCheckListExerciseMethodVwConfig : IEntityTypeConfiguration<BcmEtCheckListExerciseMethodVw>
    {
        public void Configure(EntityTypeBuilder<BcmEtCheckListExerciseMethodVw> entity)
        {
            entity.ToView("BCM_ET_CheckListExerciseMethod_VW");

        }
    }


}
