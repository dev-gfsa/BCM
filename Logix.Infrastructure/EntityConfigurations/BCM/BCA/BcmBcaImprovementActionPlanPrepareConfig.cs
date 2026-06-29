using Logix.Domain.BCA;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCA
{
    public class BcmBcaImprovementActionPlanPrepareConfig : IEntityTypeConfiguration<BcmBcaImprovementActionPlanPrepare>
    {
        public void Configure(EntityTypeBuilder<BcmBcaImprovementActionPlanPrepare> entity)
        {
            entity.Property(e => e.CreateOn).HasDefaultValueSql("(getdate())");

            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");

            entity.Property(e => e.ModifiedOn).HasDefaultValueSql("(getdate())");
        }
    }
}
