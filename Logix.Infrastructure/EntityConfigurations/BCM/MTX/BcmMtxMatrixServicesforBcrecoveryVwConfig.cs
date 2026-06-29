using Logix.Domain.BCM.MTX;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.MTX
{
    public class BcmMtxMatrixServicesforBcrecoveryVwConfig : IEntityTypeConfiguration<BcmMtxMatrixServicesforBcrecoveryVw>
    {
        public void Configure(EntityTypeBuilder<BcmMtxMatrixServicesforBcrecoveryVw> entity)
        {
            entity.ToView("BCM_MTX_MatrixServicesforBCRecoveryVw");
        }
    }
}