using Logix.Domain.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.Main
{
    public class SysDepartmentConfig : IEntityTypeConfiguration<SysDepartment>
    {
        public void Configure(EntityTypeBuilder<SysDepartment> entity)
        {
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getutcdate())");

            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");

            entity.Property(e => e.Isdel).HasDefaultValueSql("((0))");

            entity.Property(e => e.IsResidence).HasDefaultValueSql("((0))");
        }
    }

}
