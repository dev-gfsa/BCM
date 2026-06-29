using Logix.Domain.BCM.Crises;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Logix.Infrastructure.EntityConfigurations.BCM.Crises
{
    public class BcmCmpExternalVendorCommuncationVwConfig : IEntityTypeConfiguration<BcmCmpExternalVendorCommuncationVw>
    {
        public void Configure(EntityTypeBuilder<BcmCmpExternalVendorCommuncationVw> entity)
        {
            entity.ToView("BCM_CMP_ExternalVendorCommuncationVW");

        }
    }

}
