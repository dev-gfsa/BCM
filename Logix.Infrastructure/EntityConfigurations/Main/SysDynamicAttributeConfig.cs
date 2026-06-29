using Logix.Domain.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.Main
{
    public class SysDynamicAttributeConfig : IEntityTypeConfiguration<SysDynamicAttribute>
    {
        public void Configure(EntityTypeBuilder<SysDynamicAttribute> entity)
        {
            entity.Property(e => e.DynamicAttributeId).HasDefaultValueSql("(newid())");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");
            entity.Property(e => e.LookUpCatagoriesId).HasDefaultValueSql("((0))");
        }
    }
}
