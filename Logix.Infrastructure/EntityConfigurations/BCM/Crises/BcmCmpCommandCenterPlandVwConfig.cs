using Logix.Domain.BCM.Crises;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Logix.Infrastructure.EntityConfigurations.BCM.Crises
{
    public class BcmCmpCommandCenterPlandVwConfig : IEntityTypeConfiguration<BcmCmpCommandCenterPlandVw>
    {
        public void Configure(EntityTypeBuilder<BcmCmpCommandCenterPlandVw> entity)
        {
            entity.ToView("BCM_CMP_CommandCenterPlandVw");

        }
    }

}
