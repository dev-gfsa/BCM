using Logix.Domain.BCM.ITDRP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.ITDRP
{
    public class BcmItdrApproversVwConfig : IEntityTypeConfiguration<BcmItdrApproversVw>
    {
        public void Configure(EntityTypeBuilder<BcmItdrApproversVw> entity)
        {
            entity.ToView("BCM_ITDR_ApproversVw");
        }
    }
}
