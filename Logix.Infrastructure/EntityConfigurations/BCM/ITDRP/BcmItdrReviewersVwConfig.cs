using Logix.Domain.BCM.ITDRP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.ITDRP
{
    public class BcmItdrReviewersVwConfig : IEntityTypeConfiguration<BcmItdrReviewersVw>
    {
        public void Configure(EntityTypeBuilder<BcmItdrReviewersVw> entity)
        {
            entity.ToView("BCM_ITDR_ReviewersVw");
        }
    }
}
