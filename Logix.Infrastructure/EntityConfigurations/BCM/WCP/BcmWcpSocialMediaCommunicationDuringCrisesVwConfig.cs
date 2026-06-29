using Logix.Domain.BCM.WCP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Logix.Infrastructure.EntityConfigurations.BCM.WCP

{
    public class BcmWcpSocialMediaCommunicationDuringCrisesVwConfig : IEntityTypeConfiguration<BcmWcpSocialMediaCommunicationDuringCrisesVw> //BcmWcpSocialMediaCommunicationDuringCrisesVw
    {
        public void Configure(EntityTypeBuilder<BcmWcpSocialMediaCommunicationDuringCrisesVw> entity)
        {
            entity.ToView("BCM_WCP_SocialMediaCommunicationDuringCrisesVw");
        }
    }


}