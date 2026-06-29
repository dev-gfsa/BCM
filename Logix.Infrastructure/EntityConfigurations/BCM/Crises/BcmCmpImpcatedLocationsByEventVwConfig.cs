using Logix.Domain.BCM.Crises;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Logix.Infrastructure.EntityConfigurations.BCM.Crises
{
    public class BcmCmpImpcatedLocationsByEventVwConfig : IEntityTypeConfiguration<BcmCmpImpcatedLocationsByEventVw>
    {
        public void Configure(EntityTypeBuilder<BcmCmpImpcatedLocationsByEventVw> entity)
        {
            entity.ToView("BCM_CMP_ImpcatedLocationsByEventVw");

        }
    }

}
