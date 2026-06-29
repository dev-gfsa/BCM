using Logix.Domain.BCM.Crises;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Logix.Infrastructure.EntityConfigurations.BCM.Crises
{
    public class BcmCmpTestsExercisesVwConfig : IEntityTypeConfiguration<BcmCmpTestsExercisesVw>
    {
        public void Configure(EntityTypeBuilder<BcmCmpTestsExercisesVw> entity)
        {

            entity.ToView("BCM_CMP_TestsExercisesVw");
        }
    }

}
