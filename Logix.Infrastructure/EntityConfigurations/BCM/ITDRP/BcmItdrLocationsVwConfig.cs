using Logix.Domain.BCM.ITDRP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.ITDRP
{
    public class BcmItdrLocationsVwConfig : IEntityTypeConfiguration<BcmItdrLocationsVw>
    {
        public void Configure(EntityTypeBuilder<BcmItdrLocationsVw> entity)
        {
            entity.ToView("BCM_ITDR_LocationsVw");
        }
    }
}
