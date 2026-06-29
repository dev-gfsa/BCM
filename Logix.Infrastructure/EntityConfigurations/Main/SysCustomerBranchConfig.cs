using Logix.Domain.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.Main
{
    public class SysCustomerBranchConfig : IEntityTypeConfiguration<SysCustomerBranch>
    {
        public void Configure(EntityTypeBuilder<SysCustomerBranch> entity)
        {
            entity.Property(e => e.Id).ValueGeneratedOnAdd();

            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");
        }
    }
}
