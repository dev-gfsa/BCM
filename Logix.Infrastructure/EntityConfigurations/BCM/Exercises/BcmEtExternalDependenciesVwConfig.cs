using Logix.Domain.BCM.Exercises;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.Exercises
{
    public class BcmEtExternalDependenciesVwConfig : IEntityTypeConfiguration<BcmEtExternalDependenciesVw>
    {
        public void Configure(EntityTypeBuilder<BcmEtExternalDependenciesVw> entity)
        {
            entity.ToView("BCM_ET_ExternalDependencies_VW");

        }
    }


}
