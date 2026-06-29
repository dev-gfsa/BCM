using Logix.Domain.BCM.Crises;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Logix.Infrastructure.EntityConfigurations.BCM.Crises
{
    public class BcmCmpCommunicationChannelsTargetAudianceTypeVwConfig : IEntityTypeConfiguration<BcmCmpCommunicationChannelsTargetAudianceTypeVw>
    {
        public void Configure(EntityTypeBuilder<BcmCmpCommunicationChannelsTargetAudianceTypeVw> entity)
        {
            entity.ToView("BCM_CMP_CommunicationChannelsTargetAudianceType_VW");


        }
    }

}
