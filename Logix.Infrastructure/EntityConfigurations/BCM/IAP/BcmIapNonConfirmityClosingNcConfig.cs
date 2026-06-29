using Logix.Domain.BCM.IAP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.IAP
{
    public class BcmIapNonConfirmityClosingNcConfig : IEntityTypeConfiguration<BcmIapNonConfirmityClosingNc>
    {
        public void Configure(EntityTypeBuilder<BcmIapNonConfirmityClosingNc> entity)
        {
            entity.HasKey(e => e.Id).HasName("PK__BCM_IAP___3214EC070EE92C72");

            entity.Property(e => e.CreateOn).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");
            entity.Property(e => e.ModifiedOn).HasDefaultValueSql("(getdate())");
        }
    }

}
