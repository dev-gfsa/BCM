using Logix.Domain.BCM.Crises;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Logix.Infrastructure.EntityConfigurations.BCM.Crises
{
    public class BcmCmpImpcatedVendorsByEventVwConfig : IEntityTypeConfiguration<BcmCmpImpcatedVendorsByEventVw>
    {
        public void Configure(EntityTypeBuilder<BcmCmpImpcatedVendorsByEventVw> entity)
        {
            entity.ToView("BCM_CMP_ImpcatedVendorsByEventVw");

        }
    }

}
