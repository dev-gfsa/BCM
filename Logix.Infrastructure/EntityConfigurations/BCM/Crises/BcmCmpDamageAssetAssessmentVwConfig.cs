using Logix.Domain.BCM.Crises;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Logix.Infrastructure.EntityConfigurations.BCM.Crises
{
    public class BcmCmpDamageAssetAssessmentVwConfig : IEntityTypeConfiguration<BcmCmpDamageAssetAssessmentVw>
    {
        public void Configure(EntityTypeBuilder<BcmCmpDamageAssetAssessmentVw> entity)
        {
            entity.ToView("BCM_CMP_DamageAssetAssessmentVw");

        }
    }

}
