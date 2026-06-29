using Logix.Domain.BCM.CM;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.CM
{
    public class BcmCmChangeExecutionRecordVwConfig : IEntityTypeConfiguration<BcmCmChangeExecutionRecordVw>
    {
        public void Configure(EntityTypeBuilder<BcmCmChangeExecutionRecordVw> entity)
        {
            entity.ToView("BCM_CM_ChangeExecutionRecord_VW");
        }

    }
}
