using Logix.Domain.BCM.ITDRP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.ITDRP
{
    public class BcmItdrServicesandAttributesPlansVwConfig : IEntityTypeConfiguration<BcmItdrServicesandAttributesPlansVw>
    {
        public void Configure(EntityTypeBuilder<BcmItdrServicesandAttributesPlansVw> entity)
        {
            entity.ToView("BCM_ITDR_ServicesandAttributesPlansVw");
        }
    }
}
