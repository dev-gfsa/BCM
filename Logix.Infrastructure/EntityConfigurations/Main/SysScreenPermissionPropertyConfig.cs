using Logix.Domain.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.Main
{
    public class SysScreenPermissionPropertyConfig : IEntityTypeConfiguration<SysScreenPermissionProperty>
    {
        public void Configure(EntityTypeBuilder<SysScreenPermissionProperty> entity)
        {
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getutcdate())");

            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");
        }
    }

}
