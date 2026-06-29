using Logix.Domain.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.Main
{
    public class SysScreenPermissionConfig : IEntityTypeConfiguration<SysScreenPermission>
    {
        public void Configure(EntityTypeBuilder<SysScreenPermission> entity)
        {
            entity.HasKey(e => e.PriveId).HasName("PK_Sys_SCREEN_PERMISSION2");
        }
    }

}
