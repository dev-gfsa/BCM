using Logix.Domain.BCM.ITDRP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.ITDRP
{
    public class BcmItdrDocumentsVwConfig : IEntityTypeConfiguration<BcmItdrDocumentsVw>
    {
        public void Configure(EntityTypeBuilder<BcmItdrDocumentsVw> entity)
        {
            entity.ToView("BCM_ITDR_DocumentsVw");
        }
    }
}
