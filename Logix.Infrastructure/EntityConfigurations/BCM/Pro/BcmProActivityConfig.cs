using Logix.Domain.BCM.Pro;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.Pro
{
    public class BcmProActivityConfig : IEntityTypeConfiguration<BcmProActivity> //Activity 
    {
        public void Configure(EntityTypeBuilder<BcmProActivity> entity)
        {
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");
        }
    }
}
