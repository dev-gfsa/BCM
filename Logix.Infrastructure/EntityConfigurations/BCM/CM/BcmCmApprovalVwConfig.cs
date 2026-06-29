using Logix.Domain.BCM.CM;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.CM
{
    public class BcmCmApprovalVwConfig : IEntityTypeConfiguration<BcmCmApprovalVw>
    {
        public void Configure(EntityTypeBuilder<BcmCmApprovalVw> entity)
        {
            entity.ToView("BCM_CM_Approval_Vw");
        }

    }

}
