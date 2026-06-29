using Logix.Domain.BCM.BCA;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCA
{
    public class BcmBcaCorrectiveActionFormVwConfig : IEntityTypeConfiguration<BcmBcaCorrectiveActionFormVw>
    {
        public void Configure(EntityTypeBuilder<BcmBcaCorrectiveActionFormVw> entity)
        {
            entity.ToView("BCM_BCA_CorrectiveActionFormVw");
        }
    }
}
