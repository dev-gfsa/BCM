using Logix.Domain.BCM.IAP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.IAP
{
    public class BcmIapAuditScheduleAuthorConfig : IEntityTypeConfiguration<BcmIapAuditScheduleAuthor>
    {
        public void Configure(EntityTypeBuilder<BcmIapAuditScheduleAuthor> entity)
        {
            entity.HasKey(e => e.Id).HasName("PK__BCM_IAP___3214EC074B02825A");

            entity.Property(e => e.CreateOn).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");
            entity.Property(e => e.ModifiedOn).HasDefaultValueSql("(getdate())");
        }
    }

}
