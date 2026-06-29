using Logix.Domain.BCM.ATP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.ATP
{
    public class BcmAtpTrainingConfig : IEntityTypeConfiguration<BcmAtpTraining>
    {
        public void Configure(EntityTypeBuilder<BcmAtpTraining> entity)
        {
            entity.HasKey(e => e.Id).HasName("PK__BCM_ATP___3214EC07AC3F2C2C");

            entity.Property(e => e.CreateOn).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");
            entity.Property(e => e.ModifiedOn).HasDefaultValueSql("(getdate())");
        }
    }
}
