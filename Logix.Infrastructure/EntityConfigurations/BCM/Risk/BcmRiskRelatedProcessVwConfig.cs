using Logix.Domain.BCM.Risk;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.Risk
{
    public class BcmRiskRelatedProcessVwConfig : IEntityTypeConfiguration<BcmRiskRelatedProcessVw>
    {
        public void Configure(EntityTypeBuilder<BcmRiskRelatedProcessVw> entity)
        {
            entity.ToView("BCM_Risk_RelatedProcessVw");

        }
    }
}
