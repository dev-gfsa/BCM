using Logix.Domain.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.Main
{
    public class SysCustomerGroupConfig : IEntityTypeConfiguration<SysCustomerGroup>
    {
        public void Configure(EntityTypeBuilder<SysCustomerGroup> entity)
        {
            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");
        }
    }
}
