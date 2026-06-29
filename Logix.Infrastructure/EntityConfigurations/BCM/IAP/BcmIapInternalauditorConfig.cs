using Logix.Domain.BCM.IAP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.IAP
{
    public class BcmIapInternalauditorConfig : IEntityTypeConfiguration<BcmIapInternalauditor>
    {
        public void Configure(EntityTypeBuilder<BcmIapInternalauditor> entity)
        {
            entity.HasKey(e => e.Id).HasName("PK__BCM_IAP___3214EC0798DEF292");

            entity.Property(e => e.CreateOn).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");
            entity.Property(e => e.ModifiedOn).HasDefaultValueSql("(getdate())");
        }
    }

}
