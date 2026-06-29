using Logix.Domain.BCM.Exercises;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.Exercises
{
    public class BcmEtControlActionTeamVwConfig : IEntityTypeConfiguration<BcmEtControlActionTeamVw>
    {
        public void Configure(EntityTypeBuilder<BcmEtControlActionTeamVw> entity)
        {

            entity.ToView("BCM_ET_ControlActionTeam_VW");
        }
    }


}
