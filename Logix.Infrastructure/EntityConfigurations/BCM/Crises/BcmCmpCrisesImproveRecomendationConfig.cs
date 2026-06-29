using Logix.Domain.BCM.Crises;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Logix.Infrastructure.EntityConfigurations.BCM.Crises
{
    public class BcmCmpCrisesImproveRecomendationConfig : IEntityTypeConfiguration<BcmCmpCrisesImproveRecomendation>
    {
        public void Configure(EntityTypeBuilder<BcmCmpCrisesImproveRecomendation> entity)
        {
            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");

        }
    }

}
