using Logix.Domain.BCM.Exercises;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.Exercises
{
    public class BcmEtExercisesReportVwConfig : IEntityTypeConfiguration<BcmEtExercisesReportVw>
    {
        public void Configure(EntityTypeBuilder<BcmEtExercisesReportVw> entity)
        {
            entity.ToView("BCM_ET_ExercisesReport_VW");

        }
    }
}
