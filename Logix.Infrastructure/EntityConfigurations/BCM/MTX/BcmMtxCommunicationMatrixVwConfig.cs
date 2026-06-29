using Logix.Domain.BCM.MTX;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.MTX
{
    public class BcmMtxCommunicationMatrixVwConfig : IEntityTypeConfiguration<BcmMtxCommunicationMatrixVw>
    {
        public void Configure(EntityTypeBuilder<BcmMtxCommunicationMatrixVw> entity)
        {
            entity.ToView("BCM_MTX_CommunicationMatrixVw");
        }
    }
}