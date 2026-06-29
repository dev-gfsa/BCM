using Logix.Domain.BCM.Risk;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.Risk
{
    public class BcmRiskRelatedDocumentsVwConfig : IEntityTypeConfiguration<BcmRiskRelatedDocumentsVw>
    {
        public void Configure(EntityTypeBuilder<BcmRiskRelatedDocumentsVw> entity)
        {
            entity.ToView("BCM_Risk_RelatedDocumentsVw");

        }
    }
}
