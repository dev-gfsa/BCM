using Logix.Domain.BCM.Crises;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Logix.Infrastructure.EntityConfigurations.BCM.Crises
{
    public class BcmCmpDamagedAssetsDetailVwConfig : IEntityTypeConfiguration<BcmCmpDamagedAssetsDetailVw>
    {
        public void Configure(EntityTypeBuilder<BcmCmpDamagedAssetsDetailVw> entity)
        {
            entity.ToView("BCM_CMP_DamagedAssetsDetail_VW");

        }
    }

}
