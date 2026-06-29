using Logix.Domain.BCM.ITDRP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.ITDRP
{
    public class BcmItdrpServicesAttributeConfig : IEntityTypeConfiguration<BcmItdrpServicesAttribute>
    {
        public void Configure(EntityTypeBuilder<BcmItdrpServicesAttribute> entity)
        {
            entity.Property(e => e.CreateOn).HasDefaultValueSql("(getdate())");

            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");

            entity.Property(e => e.ModifiedOn).HasDefaultValueSql("(getdate())");
        }
    }
}
