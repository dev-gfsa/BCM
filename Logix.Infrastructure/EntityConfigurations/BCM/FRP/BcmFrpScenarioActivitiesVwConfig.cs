using Logix.Domain.BCM.FRP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.FRP

{
    public class BcmFrpScenarioActivitiesVwConfig : IEntityTypeConfiguration<BcmFrpScenarioActivitiesVw>
    {
        public void Configure(EntityTypeBuilder<BcmFrpScenarioActivitiesVw> entity)
        {
            entity.ToView("BCM_FRP_ScenarioActivities_VW");
        }
    }
}