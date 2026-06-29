using Logix.Domain.WA;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.WA
{
    public class WaWhatsappSettingConfig : IEntityTypeConfiguration<WaWhatsappSetting>
    {
        public void Configure(EntityTypeBuilder<WaWhatsappSetting> entity)
        {
            //entity.Property(e => e.SystemId).ValueGeneratedNever();

            entity.Property(e => e.IsActive).HasDefaultValueSql("((0))");
            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");

        }
    }

}
