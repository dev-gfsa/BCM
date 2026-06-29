using Logix.Domain.BCM.WCP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Logix.Infrastructure.EntityConfigurations.BCM.WCP

{
    public class BcmWcpExternalCommunicationVwConfig : IEntityTypeConfiguration<BcmWcpExternalCommunicationVw> //BcmWcpExternalCommunicationVw
    {
        public void Configure(EntityTypeBuilder<BcmWcpExternalCommunicationVw> entity)
        {
            entity.ToView("BCM_WCP_ExternalCommunicationVw");

        }
    }
}