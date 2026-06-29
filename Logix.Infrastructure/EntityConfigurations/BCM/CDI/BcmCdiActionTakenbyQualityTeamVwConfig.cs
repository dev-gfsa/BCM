using Logix.Domain.BCM.CDI;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.CDI
{

    public class BcmCdiActionTakenbyQualityTeamVwConfig : IEntityTypeConfiguration<BcmCdiActionTakenbyQualityTeamVw>
    {
        public void Configure(EntityTypeBuilder<BcmCdiActionTakenbyQualityTeamVw> entity)
        {
            entity.ToView("BCM_CDI_ActionTakenbyQualityTeamVw");

        }
    }

}