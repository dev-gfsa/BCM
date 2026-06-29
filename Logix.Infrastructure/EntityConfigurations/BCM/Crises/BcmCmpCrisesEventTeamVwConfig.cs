using Logix.Domain.BCM.Crises;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.Crises
{
    public class BcmCmpCrisesEventTeamVwConfig : IEntityTypeConfiguration<BcmCmpCrisesEventTeamVw>
    {
        public void Configure(EntityTypeBuilder<BcmCmpCrisesEventTeamVw> entity)
        {
            entity.ToView("BCM_CMP_CrisesEventTeamVw");

        }
    }

}
