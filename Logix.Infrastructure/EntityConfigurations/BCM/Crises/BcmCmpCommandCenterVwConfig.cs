using Logix.Domain.BCM.Crises;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Logix.Infrastructure.EntityConfigurations.BCM.Crises
{
    public class BcmCmpCommandCenterVwConfig : IEntityTypeConfiguration<BcmCmpCommandCenterVw>
    {
        public void Configure(EntityTypeBuilder<BcmCmpCommandCenterVw> entity)
        {
            entity.ToView("BCM_CMP_CommandCenterVw");

        }
    }

}
