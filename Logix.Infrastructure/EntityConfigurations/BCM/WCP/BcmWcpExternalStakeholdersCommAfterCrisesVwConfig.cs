using Logix.Domain.BCM.WCP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Logix.Infrastructure.EntityConfigurations.BCM.WCP

{
    public class BcmWcpExternalStakeholdersCommAfterCrisesVwConfig : IEntityTypeConfiguration<BcmWcpExternalStakeholdersCommAfterCrisesVw> //BcmWcpExternalStakeholdersCommAfterCrisesVw
    {
        public void Configure(EntityTypeBuilder<BcmWcpExternalStakeholdersCommAfterCrisesVw> entity)
        {
            entity.ToView("BCM_WCP_ExternalStakeholdersCommAfterCrisesVw");
        }
    }


}