using Logix.Domain.BCM.Risk;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.Risk
{
    public class BcmRiskControlsVwConfig : IEntityTypeConfiguration<BcmRiskControlsVw>
    {
        public void Configure(EntityTypeBuilder<BcmRiskControlsVw> entity)
        {
            entity.ToView("BCM_Risk_ControlsVw");

        }
    }
}
