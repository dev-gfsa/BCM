using Logix.Domain.BCM.Crises;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Logix.Infrastructure.EntityConfigurations.BCM.Crises
{
    public class BcmCmpSetupCommandCenterVwConfig : IEntityTypeConfiguration<BcmCmpSetupCommandCenterVw>
    {
        public void Configure(EntityTypeBuilder<BcmCmpSetupCommandCenterVw> entity)
        {
            entity.ToView("BCM_CMP_SetupCommandCenterVW");

        }
    }

}
