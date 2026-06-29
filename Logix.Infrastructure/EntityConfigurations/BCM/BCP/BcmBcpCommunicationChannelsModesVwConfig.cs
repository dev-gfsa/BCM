using Logix.Domain.BCM.BCP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.BCP
{
    public class BcmBcpCommunicationChannelsModesVwConfig : IEntityTypeConfiguration<BcmBcpCommunicationChannelsModesVw> //BcmBcpCommunicationChannelsModesVw 
    {
        public void Configure(EntityTypeBuilder<BcmBcpCommunicationChannelsModesVw> entity)
        {
            entity.ToView("BCM_BCP_CommunicationChannelsModesVw");
        }
    }
}
