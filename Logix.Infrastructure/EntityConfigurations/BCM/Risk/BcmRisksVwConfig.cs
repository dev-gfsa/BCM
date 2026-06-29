using Logix.Domain.BCM.Risk;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.Risk
{
    public class BcmRisksVwConfig : IEntityTypeConfiguration<BcmRisksVw>
    {
        public void Configure(EntityTypeBuilder<BcmRisksVw> entity)
        {
            entity.ToView("BCM_RisksVw");
        }
    }
}
