using Logix.Domain.BCM.CM;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.CM
{
    public class BcmCmRequestResourceRequirementVwConfig : IEntityTypeConfiguration<BcmCmRequestResourceRequirementVw>
    {
        public void Configure(EntityTypeBuilder<BcmCmRequestResourceRequirementVw> entity)
        {
            entity.ToView("BCM_CM_Request_Resource_Requirement_VW");
        }

    }

}
