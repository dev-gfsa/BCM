using Logix.Domain.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.Main
{
    public class SysSettingExportConfig : IEntityTypeConfiguration<SysSettingExport>
    {
        public void Configure(EntityTypeBuilder<SysSettingExport> entity)
        {
            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");
        }
    }


}
