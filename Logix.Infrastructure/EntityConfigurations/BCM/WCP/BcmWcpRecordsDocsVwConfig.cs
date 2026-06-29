using Logix.Domain.BCM.WCP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Logix.Infrastructure.EntityConfigurations.BCM.WCP

{
    public class BcmWcpRecordsDocsVwConfig : IEntityTypeConfiguration<BcmWcpRecordsDocsVw> //BcmWcpRecordsDocsVw
    {
        public void Configure(EntityTypeBuilder<BcmWcpRecordsDocsVw> entity)
        {
            entity.ToView("BCM_WCP_RecordsDocsVw");
        }
    }
}