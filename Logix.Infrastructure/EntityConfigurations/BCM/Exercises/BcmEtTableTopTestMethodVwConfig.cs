using Logix.Domain.BCM.Exercises;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.Exercises
{
    public class BcmEtTableTopTestMethodVwConfig : IEntityTypeConfiguration<BcmEtTableTopTestMethodVw>
    {
        public void Configure(EntityTypeBuilder<BcmEtTableTopTestMethodVw> entity)
        {
            entity.ToView("BCM_ET_TableTopTestMethod_VW");

        }
    }
}
