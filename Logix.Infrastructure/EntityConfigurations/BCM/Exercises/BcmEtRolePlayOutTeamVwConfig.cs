using Logix.Domain.BCM.Exercises;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.Exercises
{
    public class BcmEtRolePlayOutTeamVwConfig : IEntityTypeConfiguration<BcmEtRolePlayOutTeamVw>
    {
        public void Configure(EntityTypeBuilder<BcmEtRolePlayOutTeamVw> entity)
        {
            entity.ToView("BCM_ET_RolePlayOutTeam_VW");

        }
    }


}
