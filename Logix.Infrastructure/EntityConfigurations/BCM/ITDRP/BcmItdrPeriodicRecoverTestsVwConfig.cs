using Logix.Domain.BCM.ITDRP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.ITDRP
{
    public class BcmItdrPeriodicRecoverTestsVwConfig : IEntityTypeConfiguration<BcmItdrPeriodicRecoverTestsVw>
    {
        public void Configure(EntityTypeBuilder<BcmItdrPeriodicRecoverTestsVw> entity)
        {
            entity.ToView("BCM_ITDR_PeriodicRecoverTestsVw");
        }
    }
}
