using Logix.Domain.BCM.Risk;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.Risk
{
    public class BcmRiskContextCategoryConfig : IEntityTypeConfiguration<BcmRiskContextCategory>
    {
        public void Configure(EntityTypeBuilder<BcmRiskContextCategory> entity)
        {
            entity.HasKey(e => e.Id).HasName("PK__BCM_Risk__3214EC07C05162F1");

            entity.Property(e => e.CreateOn).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");
            entity.Property(e => e.ModifiedOn).HasDefaultValueSql("(getdate())");
        }
    }
}
