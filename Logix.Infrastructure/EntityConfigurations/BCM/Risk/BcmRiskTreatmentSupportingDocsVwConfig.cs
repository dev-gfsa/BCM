using Logix.Domain.BCM.Risk;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.Risk
{
    public class BcmRiskTreatmentSupportingDocsVwConfig : IEntityTypeConfiguration<BcmRiskTreatmentSupportingDocsVw>
    {
        public void Configure(EntityTypeBuilder<BcmRiskTreatmentSupportingDocsVw> entity)
        {
            entity.ToView("BCM_Risk_TreatmentSupportingDocsVw");
        }
    }
}
