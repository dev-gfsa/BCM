using Logix.Domain.BCM.WCP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Logix.Infrastructure.EntityConfigurations.BCM.WCP

{
    public class BcmWcpExternalStakeholdersCommDuringCrisesVwConfig : IEntityTypeConfiguration<BcmWcpExternalStakeholdersCommDuringCrisesVw> //BcmWcpExternalStakeholdersCommDuringCrisesVw
    {
        public void Configure(EntityTypeBuilder<BcmWcpExternalStakeholdersCommDuringCrisesVw> entity)
        {
            entity.ToView("BCM_WCP_ExternalStakeholdersCommDuringCrisesVw");
        }
    }


}