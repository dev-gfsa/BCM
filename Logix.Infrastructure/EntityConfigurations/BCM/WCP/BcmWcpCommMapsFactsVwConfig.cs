using Logix.Domain.BCM.WCP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Logix.Infrastructure.EntityConfigurations.BCM.WCP

{
    public class BcmWcpCommMapsFactsVwConfig : IEntityTypeConfiguration<BcmWcpCommMapsFactsVw> //BcmWcpCommMapsFactsVw
    {
        public void Configure(EntityTypeBuilder<BcmWcpCommMapsFactsVw> entity)
        {
            entity.ToView("BCM_WCP_CommMapsFacts_VW");

        }
    }
}