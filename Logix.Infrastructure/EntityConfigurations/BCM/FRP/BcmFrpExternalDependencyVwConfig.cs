using Logix.Domain.BCM.FRP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Logix.Infrastructure.EntityConfigurations.BCM.FRP
{
    public class BcmFrpExternalDependencyVwConfig : IEntityTypeConfiguration<BcmFrpExternalDependencyVw>
    {
        public void Configure(EntityTypeBuilder<BcmFrpExternalDependencyVw> entity)
        {
            entity.ToView("BCM_FRP_ExternalDependencyVw");
        }
    }
}