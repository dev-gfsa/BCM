using Logix.Domain.BCM.Exercises;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.Exercises
{
    public class BcmEtExercisesTestCalenderVwConfig : IEntityTypeConfiguration<BcmEtExercisesTestCalenderVw>
    {
        public void Configure(EntityTypeBuilder<BcmEtExercisesTestCalenderVw> entity)
        {
            entity.ToView("BCM_ET_ExercisesTestCalender_VW");


        }
    }
}
