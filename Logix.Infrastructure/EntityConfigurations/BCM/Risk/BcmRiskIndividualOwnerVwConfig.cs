using Logix.Domain.BCM.Risk;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.Risk
{
    public class BcmRiskIndividualOwnerVwConfig : IEntityTypeConfiguration<BcmRiskIndividualOwnerVw>
    {
        public void Configure(EntityTypeBuilder<BcmRiskIndividualOwnerVw> entity)
        {
            entity.ToView("BCM_Risk_IndividualOwnerVw");

        }
    }
}
