using Logix.Domain.BCM.Pro;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.Pro
{
    public class BcmProActivityOwnerConfig : IEntityTypeConfiguration<BcmProActivityOwner> //ProActivityOwner 
    {
        public void Configure(EntityTypeBuilder<BcmProActivityOwner> entity)
        {
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");
        }
    }
}
