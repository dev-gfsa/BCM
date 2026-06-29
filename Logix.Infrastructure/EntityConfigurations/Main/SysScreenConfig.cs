using Logix.Domain.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.Main
{
    public class SysScreenConfig : IEntityTypeConfiguration<SysScreen>
    {
        public void Configure(EntityTypeBuilder<SysScreen> entity)
        {
            entity.HasKey(e => e.ScreenId)
                    .HasName("PK_Sys_SCREEN");

            entity.Property(e => e.ScreenId).ValueGeneratedNever();
        }
    }

}
