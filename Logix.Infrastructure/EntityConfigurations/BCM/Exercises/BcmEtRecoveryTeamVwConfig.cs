using Logix.Domain.BCM.Exercises;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.Exercises
{
    public class BcmEtRecoveryTeamVwConfig : IEntityTypeConfiguration<BcmEtRecoveryTeamVw>
    {
        public void Configure(EntityTypeBuilder<BcmEtRecoveryTeamVw> entity)
        {
            entity.ToView("BCM_ET_RecoveryTeam_VW");

        }
    }


}
