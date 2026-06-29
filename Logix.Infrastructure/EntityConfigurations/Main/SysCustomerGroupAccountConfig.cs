using Logix.Domain.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.Main
{
    public class SysCustomerGroupAccountConfig : IEntityTypeConfiguration<SysCustomerGroupAccount>
    {
        public void Configure(EntityTypeBuilder<SysCustomerGroupAccount> entity)
        {
            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");
        }
    }
}
