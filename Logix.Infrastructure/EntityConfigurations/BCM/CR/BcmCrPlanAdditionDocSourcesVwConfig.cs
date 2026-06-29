using Logix.Domain.BCM.BCM_CR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.CR
{
    public class BcmCrPlanAdditionDocSourcesVwConfig : IEntityTypeConfiguration<BcmCrPlanAdditionDocSourcesVw>
    {
        public void Configure(EntityTypeBuilder<BcmCrPlanAdditionDocSourcesVw> entity)
        {
            entity.ToView("BCM_CR_PlanAddition_DocSources_VW");
        }
    }
}