using Logix.Domain.BCM.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.Main
{

    public class BcmVendorVendorServicingConfig : IEntityTypeConfiguration<BcmVendorVendorServicing> //VendorVendorServicing 
    {
        public void Configure(EntityTypeBuilder<BcmVendorVendorServicing> entity)
        {
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");
        }
    }
}
