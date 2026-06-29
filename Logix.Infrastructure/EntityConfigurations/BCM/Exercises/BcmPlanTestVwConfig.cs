using Logix.Domain.BCM.Exercises;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.Exercises
{
    public class BcmPlanTestVwConfig : IEntityTypeConfiguration<BcmPlanTestVw>
    {
        public void Configure(EntityTypeBuilder<BcmPlanTestVw> entity)
        {

            entity.ToView("BCM_PLan_Test_VW");
        }
    }


}
