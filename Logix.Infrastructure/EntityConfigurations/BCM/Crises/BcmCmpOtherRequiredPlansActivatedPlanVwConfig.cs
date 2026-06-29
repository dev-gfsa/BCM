using Logix.Domain.BCM.Crises;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Logix.Infrastructure.EntityConfigurations.BCM.Crises
{
    public class BcmCmpOtherRequiredPlansActivatedPlanVwConfig : IEntityTypeConfiguration<BcmCmpOtherRequiredPlansActivatedPlanVw>
    {
        public void Configure(EntityTypeBuilder<BcmCmpOtherRequiredPlansActivatedPlanVw> entity)
        {
            entity.ToView("BCM_CMP_OtherRequiredPlansActivated_PlanVW");


        }
    }

}
