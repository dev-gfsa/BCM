using Logix.Domain.BCM.Crises;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Logix.Infrastructure.EntityConfigurations.BCM.Crises
{
    public class BcmCmpExternalVendorCommuncationConfig : IEntityTypeConfiguration<BcmCmpExternalVendorCommuncation>
    {
        public void Configure(EntityTypeBuilder<BcmCmpExternalVendorCommuncation> entity)
        {
            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");

        }
    }

}
