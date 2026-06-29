using Logix.Domain.BCM.ITDRP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.ITDRP
{
    public class BcmItdrServicesandAppVwConfig : IEntityTypeConfiguration<BcmItdrServicesandAppVw>
    {
        public void Configure(EntityTypeBuilder<BcmItdrServicesandAppVw> entity)
        {
            entity.ToView("BCM_ITDR_ServicesandAppVw");
        }
    }
}
