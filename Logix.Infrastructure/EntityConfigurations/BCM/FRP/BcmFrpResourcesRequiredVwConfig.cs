using Logix.Domain.BCM.FRP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.FRP

{
    public class BcmFrpResourcesRequiredVwConfig : IEntityTypeConfiguration<BcmFrpResourcesRequiredVw>
    {
        public void Configure(EntityTypeBuilder<BcmFrpResourcesRequiredVw> entity)
        {
            entity.ToView("BCM_FRP_ResourcesRequiredVw");
        }
    }
}