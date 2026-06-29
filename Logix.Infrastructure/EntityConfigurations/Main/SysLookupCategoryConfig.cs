using Logix.Domain.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.Main
{
    public class SysLookupCategoryConfig : IEntityTypeConfiguration<SysLookupCategory>
    {
        public void Configure(EntityTypeBuilder<SysLookupCategory> entity)
        {
            entity.Property(e => e.CatagoriesId).ValueGeneratedNever();

            entity.Property(e => e.IsDeletable).HasDefaultValueSql("((1))");

            entity.Property(e => e.IsEditable).HasDefaultValueSql("((1))");

            entity.Property(e => e.Isdel).HasDefaultValueSql("((0))");
        }
    }

}
