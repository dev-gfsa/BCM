using Logix.Domain.BCM.Exercises;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.Exercises
{
    public class BcmEtExercisesVwConfig : IEntityTypeConfiguration<BcmEtExercisesVw>
    {
        public void Configure(EntityTypeBuilder<BcmEtExercisesVw> entity)
        {

            entity.ToView("BCM_ET_Exercises_VW");
        }
    }
}
