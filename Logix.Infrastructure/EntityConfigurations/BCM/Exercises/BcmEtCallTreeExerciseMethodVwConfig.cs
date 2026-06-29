using Logix.Domain.BCM.Exercises;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.Exercises
{
    public class BcmEtCallTreeExerciseMethodVwConfig : IEntityTypeConfiguration<BcmEtCallTreeExerciseMethodVw>
    {
        public void Configure(EntityTypeBuilder<BcmEtCallTreeExerciseMethodVw> entity)
        {
            entity.ToView("BCM_ET_CallTreeExerciseMethod_VW");

        }
    }


}
