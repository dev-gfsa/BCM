using Logix.Domain.BCM.ITDRP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.ITDRP
{
    public class BcmItdrVendorsVwConfig : IEntityTypeConfiguration<BcmItdrVendorsVw>
    {
        public void Configure(EntityTypeBuilder<BcmItdrVendorsVw> entity)
        {
            entity.ToView("BCM_ITDR_VendorsVw");
        }
    }
}
