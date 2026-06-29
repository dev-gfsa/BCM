using Logix.Domain.BCM.FRP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.FRP

{
    public class BcmFrpInternalDependencyVwConfig : IEntityTypeConfiguration<BcmFrpInternalDependencyVw>
    {
        public void Configure(EntityTypeBuilder<BcmFrpInternalDependencyVw> entity)
        {
            entity.ToView("BCM_FRP_InternalDependencyVw");
        }
    }
}