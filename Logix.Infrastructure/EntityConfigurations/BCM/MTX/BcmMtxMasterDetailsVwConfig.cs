using Logix.Domain.BCM.MTX;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.MTX
{
    public class BcmMtxMasterDetailsVwConfig : IEntityTypeConfiguration<BcmMtxMasterDetailsVw>
    {
        public void Configure(EntityTypeBuilder<BcmMtxMasterDetailsVw> entity)
        {
            entity.ToView("BCM_MTX_MasterDetailsVw");
        }
    }
}