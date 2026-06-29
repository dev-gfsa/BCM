using Logix.Domain.BCM.WCP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Logix.Infrastructure.EntityConfigurations.BCM.WCP

{
    public class BcmWcpCommunicationStructureVwConfig : IEntityTypeConfiguration<BcmWcpCommunicationStructureVw> //BcmWcpCommunicationStructureVw
    {
        public void Configure(EntityTypeBuilder<BcmWcpCommunicationStructureVw> entity)
        {
            entity.ToView("BCM_WCP_CommunicationStructureVw");

        }
    }
}