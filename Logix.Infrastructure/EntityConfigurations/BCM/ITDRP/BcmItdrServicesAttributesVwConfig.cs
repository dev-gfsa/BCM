using Logix.Domain.BCM.ITDRP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.ITDRP
{
    public class BcmItdrServicesAttributesVwConfig : IEntityTypeConfiguration<BcmItdrServicesAttributesVw>
    {
        public void Configure(EntityTypeBuilder<BcmItdrServicesAttributesVw> entity)
        {
            entity.ToView("BCM_ITDR_ServicesAttributesVw");
        }
    }
}
