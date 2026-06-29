using Logix.Domain.BCM.WCP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Logix.Infrastructure.EntityConfigurations.BCM.WCP

{
    public class BcmWcpRelatedPlansVwConfig : IEntityTypeConfiguration<BcmWcpRelatedPlansVw> // BcmWcpRelatedPlansVw
    {
        public void Configure(EntityTypeBuilder<BcmWcpRelatedPlansVw> entity)
        {
            entity.ToView("BCM_WCP_RelatedPlansVw");
        }
    }
}