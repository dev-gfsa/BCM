using Logix.Domain.BCM.BCM_CR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.CR
{
    public class BcmCrPlanRecomendedFirstAidVwConfig : IEntityTypeConfiguration<BcmCrPlanRecomendedFirstAidVw>
    {
        public void Configure(EntityTypeBuilder<BcmCrPlanRecomendedFirstAidVw> entity)
        {
            entity.ToView("BCM_CR_PlanRecomended_FirstAid_VW");
        }
    }
}