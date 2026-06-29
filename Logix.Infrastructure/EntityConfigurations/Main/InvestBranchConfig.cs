using Logix.Domain.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.Main
{
    public class InvestBranchConfig : IEntityTypeConfiguration<InvestBranch>
    {
        public void Configure(EntityTypeBuilder<InvestBranch> entity)
        {
            entity.Property(e => e.IsActive).HasDefaultValueSql("((0))");
            entity.Property(e => e.Isdel).HasDefaultValueSql("((0))");
        }
    }
}
