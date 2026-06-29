using Logix.Domain.BCM.WCP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Logix.Infrastructure.EntityConfigurations.BCM.WCP

{
    public class BcmWcpCommMapsSubFactsVwConfig : IEntityTypeConfiguration<BcmWcpCommMapsSubFactsVw> //BcmWcpCommMapsSubFactsVw
    {
        public void Configure(EntityTypeBuilder<BcmWcpCommMapsSubFactsVw> entity)
        {
            entity.ToView("BCM_WCP_CommMapsSubFacts_VW");

        }
    }
}