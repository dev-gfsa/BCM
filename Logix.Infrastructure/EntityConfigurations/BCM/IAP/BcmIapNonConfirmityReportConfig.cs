using Logix.Domain.BCM.IAP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.IAP
{
    public class BcmIapNonConfirmityReportConfig : IEntityTypeConfiguration<BcmIapNonConfirmityReport>
    {
        public void Configure(EntityTypeBuilder<BcmIapNonConfirmityReport> entity)
        {
            entity.HasKey(e => e.Id).HasName("PK__BCM_IAP___3214EC07619CAC4F");

            entity.Property(e => e.CreateOn).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");
            entity.Property(e => e.ModifiedOn).HasDefaultValueSql("(getdate())");
        }
    }

}
