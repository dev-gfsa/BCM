using Logix.Domain.BCM.Exercises;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.Exercises
{
    public class BcmEtExercisesRecordVwConfig : IEntityTypeConfiguration<BcmEtExercisesRecordVw>
    {
        public void Configure(EntityTypeBuilder<BcmEtExercisesRecordVw> entity)
        {

            entity.ToView("BCM_ET_ ExercisesRecord_VW");
        }
    }
}
