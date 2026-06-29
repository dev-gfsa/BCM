using Logix.Domain.BCM.FRP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Logix.Infrastructure.EntityConfigurations.BCM.FRP
{
    public class BcmFrpInternalContactListVwConfig : IEntityTypeConfiguration<BcmFrpInternalContactListVw>
    {
        public void Configure(EntityTypeBuilder<BcmFrpInternalContactListVw> entity)
        {
            entity.ToView("BCM_FRP_InternalContactListVw");
        }
    }
}