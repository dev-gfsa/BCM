using Logix.Domain.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.Main
{
    public class SysGroupConfig : IEntityTypeConfiguration<SysGroup>
    {
        public void Configure(EntityTypeBuilder<SysGroup> entity)
        {
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getdate())");

            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");

            entity.Property(e => e.Isdel).HasDefaultValueSql("((0))");
        }
    }

}
