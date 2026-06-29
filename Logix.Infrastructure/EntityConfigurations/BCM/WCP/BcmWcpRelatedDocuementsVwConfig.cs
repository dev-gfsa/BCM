using Logix.Domain.BCM.WCP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Logix.Infrastructure.EntityConfigurations.BCM.WCP

{
    public class BcmWcpRelatedDocuementsVwConfig : IEntityTypeConfiguration<BcmWcpRelatedDocuementsVw> //BcmWcpRelatedDocuementsVw
    {
        public void Configure(EntityTypeBuilder<BcmWcpRelatedDocuementsVw> entity)
        {
            entity.ToView("BCM_WCP_RelatedDocuementsVw");
        }
    }


}