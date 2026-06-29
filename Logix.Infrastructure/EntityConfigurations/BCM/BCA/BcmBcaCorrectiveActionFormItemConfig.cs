using Logix.Domain.BCM.BCA;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCA
{
    public class BcmBcaCorrectiveActionFormItemConfig : IEntityTypeConfiguration<BcmBcaCorrectiveActionFormItem>
    {
        public void Configure(EntityTypeBuilder<BcmBcaCorrectiveActionFormItem> entity)
        {
            entity.HasKey(e => e.Id).HasName("PK__BCM_BCA___3214EC074FD81289");
            entity.Property(e => e.CreateOn).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");
            entity.Property(e => e.ModifiedOn).HasDefaultValueSql("(getdate())");
        }
    }
}
