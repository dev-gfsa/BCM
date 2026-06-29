using Logix.Domain.BCM.Crises;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Logix.Infrastructure.EntityConfigurations.BCM.Crises
{
    public class BcmCmpCommunicationChannelsVwConfig : IEntityTypeConfiguration<BcmCmpCommunicationChannelsVw>
    {
        public void Configure(EntityTypeBuilder<BcmCmpCommunicationChannelsVw> entity)
        {
            entity.ToView("BCM_CMP_CommunicationChannelsVw");

        }
    }

}
