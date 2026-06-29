using Logix.Domain.BCM.Risk;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.Risk
{
    public class BcmRiskRelatedPolicyVwConfig : IEntityTypeConfiguration<BcmRiskRelatedPolicyVw>
    {
        public void Configure(EntityTypeBuilder<BcmRiskRelatedPolicyVw> entity)
        {
            entity.ToView("BCM_Risk_RelatedPolicyVw");

        }
    }
}
