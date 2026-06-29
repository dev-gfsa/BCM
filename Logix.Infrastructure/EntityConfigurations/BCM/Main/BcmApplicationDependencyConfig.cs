using Logix.Domain.BCM.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.Main
{

    public class BcmApplicationDependencyConfig : IEntityTypeConfiguration<BcmApplicationDependency> //ApplicationDependency 
    {
        public void Configure(EntityTypeBuilder<BcmApplicationDependency> entity)
        {
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");
        }
    }
}
