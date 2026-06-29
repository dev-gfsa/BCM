using Logix.Domain.BCM.Risk;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.Risk
{
    public class BcmRiskInterestedPartiesVwConfig : IEntityTypeConfiguration<BcmRiskInterestedPartiesVw>
    {
        public void Configure(EntityTypeBuilder<BcmRiskInterestedPartiesVw> entity)
        {
            entity.ToView("BCM_Risk_InterestedPartiesVw");
        }
    }
}
