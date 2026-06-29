using Logix.Domain.BCM.CM;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.CM
{
    public class BcmCmRequestVwConfig : IEntityTypeConfiguration<BcmCmRequestVw>
    {
        public void Configure(EntityTypeBuilder<BcmCmRequestVw> entity)
        {
            entity.ToView("BCM_CM_Request_VW");

        }

    }
}
