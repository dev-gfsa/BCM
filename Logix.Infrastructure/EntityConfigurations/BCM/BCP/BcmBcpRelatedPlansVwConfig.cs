using Logix.Domain.BCM.BCP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.BCP
{
    public class BcmBcpRelatedPlansVwConfig : IEntityTypeConfiguration<BcmBcpRelatedPlansVw> //BcmBcpRelatedPlansVw 
    {
        public void Configure(EntityTypeBuilder<BcmBcpRelatedPlansVw> entity)
        {
            entity.ToView("BCM_BCP_RelatedPlansVw");
        }
    }
}
