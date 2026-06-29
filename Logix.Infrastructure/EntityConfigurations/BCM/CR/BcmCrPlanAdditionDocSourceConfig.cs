using Logix.Domain.BCM.BCM_CR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.CR
{
    public class BcmCrPlanAdditionDocSourceConfig : IEntityTypeConfiguration<BcmCrPlanAdditionDocSource>
    {
        public void Configure(EntityTypeBuilder<BcmCrPlanAdditionDocSource> entity)
        {
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getdate())");
        }
    }
}