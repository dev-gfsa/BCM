using Logix.Domain.BCM.ITDRP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.ITDRP
{
    public class BcmItdrpServicesandAppConfig : IEntityTypeConfiguration<BcmItdrpServicesandApp>
    {
        public void Configure(EntityTypeBuilder<BcmItdrpServicesandApp> entity)
        {
            entity.Property(e => e.CreateOn).HasDefaultValueSql("(getdate())");

            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");

            entity.Property(e => e.ModifiedOn).HasDefaultValueSql("(getdate())");
        }
    }
}
