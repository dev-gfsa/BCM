using Logix.Domain.BCM.Framework;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.Framework
{
    public class BcmRecoveryProcedureMatrixConfig : IEntityTypeConfiguration<BcmRecoveryProcedureMatrix> //RecoveryProcedureMatrix 
    {
        public void Configure(EntityTypeBuilder<BcmRecoveryProcedureMatrix> entity)
        {
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");
        }
    }
}
