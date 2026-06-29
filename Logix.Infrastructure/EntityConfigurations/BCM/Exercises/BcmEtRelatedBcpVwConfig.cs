using Logix.Domain.BCM.Excersise;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.Exercises
{
    public class BcmEtRelatedBcpVwConfig : IEntityTypeConfiguration<BcmEtRelatedBcpVw>
    {
        public void Configure(EntityTypeBuilder<BcmEtRelatedBcpVw> entity)
        {

            entity.ToView("BCM_ET_RelatedBCP_VW");
        }
    }
}
