using Logix.Domain.BCM.BCA;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCA
{
    public class BcmBcaCorrectiveActionFormItemsVwConfig : IEntityTypeConfiguration<BcmBcaCorrectiveActionFormItemsVw>
    {
        public void Configure(EntityTypeBuilder<BcmBcaCorrectiveActionFormItemsVw> entity)
        {
            entity.ToView("BCM_BCA_CorrectiveActionFormItemsVw");
        }
    }
}
