using Logix.Domain.BCM.BCM_CR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.CR
{
    public class BcmCrCrisesResponseTeamVwsConfig : IEntityTypeConfiguration<BcmCrCrisesResponseTeamVw>
    {
        public void Configure(EntityTypeBuilder<BcmCrCrisesResponseTeamVw> entity)
        {
            entity.ToView("BCM_CR_CrisesResponseTeam_VW");

        }
    }
}