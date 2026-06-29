using Logix.Domain.BCM.Exercises;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.Exercises
{
    public class BcmEtSimulationTestMethodVwConfig : IEntityTypeConfiguration<BcmEtSimulationTestMethodVw>
    {
        public void Configure(EntityTypeBuilder<BcmEtSimulationTestMethodVw> entity)
        {
            entity.ToView("BCM_ET_SimulationTestMethod_VW");

        }
    }


}
