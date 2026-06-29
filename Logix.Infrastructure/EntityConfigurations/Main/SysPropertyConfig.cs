using Logix.Domain.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.Main
{
    public class SysPropertyConfig : IEntityTypeConfiguration<SysProperty>
    {
        public void Configure(EntityTypeBuilder<SysProperty> entity)
        {
            entity.Property(e => e.Id).ValueGeneratedNever();
        }
    }

}
