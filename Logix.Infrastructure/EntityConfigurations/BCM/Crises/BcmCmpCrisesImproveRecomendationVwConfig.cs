using Logix.Domain.BCM.Crises;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Logix.Infrastructure.EntityConfigurations.BCM.Crises
{
    public class BcmCmpCrisesImproveRecomendationVwConfig : IEntityTypeConfiguration<BcmCmpCrisesImproveRecomendationVw>
    {
        public void Configure(EntityTypeBuilder<BcmCmpCrisesImproveRecomendationVw> entity)
        {
            entity.ToView("BCM_CMP_CrisesImproveRecomendationVW");

        }
    }

}
