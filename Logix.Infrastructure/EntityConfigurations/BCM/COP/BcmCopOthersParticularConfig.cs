using Logix.Domain.BCM.COP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.COP
{
    public class BcmCopOthersParticularConfig : IEntityTypeConfiguration<BcmCopOthersParticular>
    {
        public void Configure(EntityTypeBuilder<BcmCopOthersParticular> entity)
        {
            entity.HasKey(e => e.Id).HasName("PK__BCM_COP___3214EC07140BA376");

            entity.Property(e => e.CreateOn).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");
            entity.Property(e => e.ModifiedOn).HasDefaultValueSql("(getdate())");
        }
    }
}