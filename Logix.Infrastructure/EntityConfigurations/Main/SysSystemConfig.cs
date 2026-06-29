using Logix.Domain.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.Main
{
    public class SysSystemConfig : IEntityTypeConfiguration<SysSystem>
    {
        public void Configure(EntityTypeBuilder<SysSystem> entity)
        {
            entity.Property(e => e.SystemId).ValueGeneratedNever();

            entity.Property(e => e.Isdel).HasDefaultValueSql("((0))");

            entity.Property(e => e.IsCore).HasDefaultValue()
                .IsRequired(true);

        }
    }

}
