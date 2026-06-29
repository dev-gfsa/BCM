using Logix.Domain.BCM.BCP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.BCP
{
    public class BcmBcpRelatedExcersiseVwConfig : IEntityTypeConfiguration<BcmBcpRelatedExcersiseVw> //BcmBcpRelatedExcersiseVw 
    {
        public void Configure(EntityTypeBuilder<BcmBcpRelatedExcersiseVw> entity)
        {
            entity.ToView("BCM_BCP_RelatedExcersiseVw");
        }
    }
}
