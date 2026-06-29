using Logix.Domain.BCM.ITDRP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.ITDRP
{
    public class BcmItdrTestPlanScheduleVwConfig : IEntityTypeConfiguration<BcmItdrTestPlanScheduleVw>
    {
        public void Configure(EntityTypeBuilder<BcmItdrTestPlanScheduleVw> entity)
        {
            entity.ToView("BCM_ITDR_TestPlanScheduleVw");
        }
    }
}
