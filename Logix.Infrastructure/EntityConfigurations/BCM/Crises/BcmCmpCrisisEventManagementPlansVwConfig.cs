using Logix.Domain.BCM.Crises;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.Crises
{
    public class BcmCmpCrisisEventManagementPlansVwConfig : IEntityTypeConfiguration<BcmCmpCrisisEventManagementPlansVw>
    {
        public void Configure(EntityTypeBuilder<BcmCmpCrisisEventManagementPlansVw> entity)
        {
            entity.ToView("BCM_CMP-CrisisEventManagementPlansVW");
        }
    }

}
