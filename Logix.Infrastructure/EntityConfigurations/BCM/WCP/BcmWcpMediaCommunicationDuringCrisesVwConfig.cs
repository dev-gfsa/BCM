using Logix.Domain.BCM.WCP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Logix.Infrastructure.EntityConfigurations.BCM.WCP

{
    public class BcmWcpMediaCommunicationDuringCrisesVwConfig : IEntityTypeConfiguration<BcmWcpMediaCommunicationDuringCrisesVw> //BcmWcpMediaCommunicationDuringCrisesVw
    {
        public void Configure(EntityTypeBuilder<BcmWcpMediaCommunicationDuringCrisesVw> entity)
        {
            entity.ToView("BCM_WCP_MediaCommunicationDuringCrisesVw");
        }
    }


}