using Logix.Domain.BCM.Risk;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.Risk
{
    public class BcmRiskImpactVwConfig : IEntityTypeConfiguration<BcmRiskImpactVw>
    {
        public void Configure(EntityTypeBuilder<BcmRiskImpactVw> entity)
        {
            entity.ToView("BCM_Risk_ImpactVw");
        }
    }
}
