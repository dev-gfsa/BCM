using Logix.Domain.BCM.BCM_CR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.CR
{
    public class BcmCrPlanRecomendedFirstAidConfig : IEntityTypeConfiguration<BcmCrPlanRecomendedFirstAid>
    {
        public void Configure(EntityTypeBuilder<BcmCrPlanRecomendedFirstAid> entity)
        {
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getdate())");
        }
    }
}