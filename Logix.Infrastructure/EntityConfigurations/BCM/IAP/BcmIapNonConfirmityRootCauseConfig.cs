using Logix.Domain.BCM.IAP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.IAP
{
    public class BcmIapNonConfirmityRootCauseConfig : IEntityTypeConfiguration<BcmIapNonConfirmityRootCause>
    {
        public void Configure(EntityTypeBuilder<BcmIapNonConfirmityRootCause> entity)
        {
            entity.HasKey(e => e.Id).HasName("PK__BCM_IAP___3214EC0770C282AC");

            entity.Property(e => e.CreateOn).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");
            entity.Property(e => e.ModifiedOn).HasDefaultValueSql("(getdate())");
        }
    }

}
