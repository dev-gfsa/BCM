using Logix.Domain.BCM.Crises;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Logix.Infrastructure.EntityConfigurations.BCM.Crises
{
    public class BcmCmpWarningandCommunicatioPlanVwConfig : IEntityTypeConfiguration<BcmCmpWarningandCommunicatioPlanVw>
    {
        public void Configure(EntityTypeBuilder<BcmCmpWarningandCommunicatioPlanVw> entity)
        {
            entity.ToView("BCM_CMP_WarningandCommunicatio_Plan_VW");


        }
    }

}
