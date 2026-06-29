using Logix.Domain.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.Main
{
    public class SysScreenPropertyConfig : IEntityTypeConfiguration<SysScreenProperty>
    {
        public void Configure(EntityTypeBuilder<SysScreenProperty> entity)
        {
            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getutcdate())");

            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");

            entity.Property(e => e.PropertyType).HasComment("نوع الخاصية هل checkbox Or Value");
        }
    }

}
