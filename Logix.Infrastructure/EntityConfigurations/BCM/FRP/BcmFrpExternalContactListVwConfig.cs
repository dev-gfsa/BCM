using Logix.Domain.BCM.FRP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Logix.Infrastructure.EntityConfigurations.BCM.FRP
{
    public class BcmFrpExternalContactListVwConfig : IEntityTypeConfiguration<BcmFrpExternalContactListVw>
    {
        public void Configure(EntityTypeBuilder<BcmFrpExternalContactListVw> entity)
        {
            entity.ToView("BCM_FRP_ExternalContactListVw");
        }
    }
}