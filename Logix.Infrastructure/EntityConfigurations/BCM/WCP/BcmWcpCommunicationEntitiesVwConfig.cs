using Logix.Domain.BCM.WCP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Logix.Infrastructure.EntityConfigurations.BCM.WCP

{
    public class BcmWcpCommunicationEntityVwConfig : IEntityTypeConfiguration<BcmWcpCommunicationEntityVw> // BcmWcpCommunicationEntityVw.
    {
        public void Configure(EntityTypeBuilder<BcmWcpCommunicationEntityVw> entity)
        {
            entity.ToView("BCM_WCP_CommunicationEntityVw");

        }
    }
}