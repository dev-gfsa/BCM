using Logix.Domain.BCM.ATP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.ATP
{
    public class BcmAtpTypeoftrainingConfig : IEntityTypeConfiguration<BcmAtpTypeoftraining>
    {
        public void Configure(EntityTypeBuilder<BcmAtpTypeoftraining> entity)
        {
            entity.HasKey(e => e.Id).HasName("PK__BCM_ATP___3214EC072277BDAC");

            entity.Property(e => e.CreateOn).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");
            entity.Property(e => e.ModifiedOn).HasDefaultValueSql("(getdate())");
        }
    }
}
