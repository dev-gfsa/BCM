

using Logix.Domain.BCM.WCP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Logix.Infrastructure.EntityConfigurations.BCM.WCP

{
    public class BcmWcpCommunicationMapsVwConfig : IEntityTypeConfiguration<BcmWcpCommunicationMapsVw>
    {
        public void Configure(EntityTypeBuilder<BcmWcpCommunicationMapsVw> entity)
        {

            entity.ToView("BCM_WCP_CommunicationMapsVw");
        }
    }
}