using Logix.Domain.BCM.Risk;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.Risk
{
    public class BcmRiskTreatmentFollowUpVwConfig : IEntityTypeConfiguration<BcmRiskTreatmentFollowUpVw>
    {
        public void Configure(EntityTypeBuilder<BcmRiskTreatmentFollowUpVw> entity)
        {
            entity.ToView("BCM_Risk_TreatmentFollowUpVw");
        }
    }
}
