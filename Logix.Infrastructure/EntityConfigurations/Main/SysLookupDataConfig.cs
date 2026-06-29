using Logix.Domain.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.Main
{
    public class SysLookupDataConfig : IEntityTypeConfiguration<SysLookupData>
    {
        public void Configure(EntityTypeBuilder<SysLookupData> entity)
        {
            entity.Property(e => e.Isdel).HasDefaultValueSql("((0))");
        }
    }

}
