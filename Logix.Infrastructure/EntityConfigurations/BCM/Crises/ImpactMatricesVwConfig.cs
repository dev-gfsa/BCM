using Logix.Domain.BCM.Crises;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Logix.Infrastructure.EntityConfigurations.BCM.Crises
{
    public class ImpactMatricesVwConfig : IEntityTypeConfiguration<ImpactMatricesVw>
    {
        public void Configure(EntityTypeBuilder<ImpactMatricesVw> entity)
        {
            entity.ToView("Impact_Matrices_Vw");
        }
    }

}
