using Logix.Domain.BCM.Exercises;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.Exercises
{
    public class BcmEtExercisesSuccessCriteriaVwConfig : IEntityTypeConfiguration<BcmEtExercisesSuccessCriteriaVw>
    {
        public void Configure(EntityTypeBuilder<BcmEtExercisesSuccessCriteriaVw> entity)
        {

            entity.ToView("BCM_ET_ExercisesSuccessCriteria_VW");
        }
    }
}
