using Logix.Domain.BCM.BCA;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCA
{
    public class BcmBcaCorrectiveActionFormConfig : IEntityTypeConfiguration<BcmBcaCorrectiveActionForm>
    {
        public void Configure(EntityTypeBuilder<BcmBcaCorrectiveActionForm> entity)
        {
            entity.HasKey(e => e.Id).HasName("PK__BCM_BCA___3214EC07C9C742B1");
            entity.Property(e => e.CreateOn).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");
            entity.Property(e => e.ModifiedOn).HasDefaultValueSql("(getdate())");
        }
    }
}
