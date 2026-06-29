using Logix.Domain.BCM.ITDRP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.ITDRP
{
    public class BcmItdrRecoveryTeamContactVwConfig : IEntityTypeConfiguration<BcmItdrRecoveryTeamContactVw>
    {
        public void Configure(EntityTypeBuilder<BcmItdrRecoveryTeamContactVw> entity)
        {
            entity.ToView("BCM_ITDR_RecoveryTeamContactVw");
        }
    }
}
