using Logix.Domain.BCM.BCM_CR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.CR
{
    public class BcmCrPlanMapsVwConfig : IEntityTypeConfiguration<BcmCrPlanMapsVw>
    {
        public void Configure(EntityTypeBuilder<BcmCrPlanMapsVw> entity)
        {
            entity.ToView("BCM_CR_Plan_Maps_VW");

        }
    }
}