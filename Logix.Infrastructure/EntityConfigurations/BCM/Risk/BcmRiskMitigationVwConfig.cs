using Logix.Domain.BCM.Risk;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.Risk
{
    public class BcmRiskMitigationVwConfig : IEntityTypeConfiguration<BcmRiskMitigationVw>
    {
        public void Configure(EntityTypeBuilder<BcmRiskMitigationVw> entity)
        {
            entity.ToView("BCM_Risk_MitigationVw");

        }
    }
}
