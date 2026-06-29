using Logix.Domain.BCM.Crises;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.Crises
{
    public class BcmCmpCriseEventVwConfig : IEntityTypeConfiguration<BcmCmpCriseEventVw>
    {
        public void Configure(EntityTypeBuilder<BcmCmpCriseEventVw> entity)
        {
            entity.ToView("BCM_CMP_CriseEventVw");

        }
    }


}
