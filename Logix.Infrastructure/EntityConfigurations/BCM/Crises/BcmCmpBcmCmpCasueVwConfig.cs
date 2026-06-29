using Logix.Domain.BCM.Crises;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.Crises
{
    public class BcmCmpBcmCmpCasueVwConfig : IEntityTypeConfiguration<BcmCmpBcmCmpCasueVw>
    {
        public void Configure(EntityTypeBuilder<BcmCmpBcmCmpCasueVw> entity)
        {

            entity.ToView("BCM_CMP_BcmCmpCasue_VW");
        }
    }


}
