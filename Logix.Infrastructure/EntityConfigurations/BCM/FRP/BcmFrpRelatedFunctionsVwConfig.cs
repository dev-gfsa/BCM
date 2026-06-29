using Logix.Domain.BCM.FRP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Logix.Infrastructure.EntityConfigurations.BCM.FRP
{
    public class BcmFrpRelatedFunctionsVwConfig : IEntityTypeConfiguration<BcmFrpRelatedFunctionsVw>
    {
        public void Configure(EntityTypeBuilder<BcmFrpRelatedFunctionsVw> entity)
        {
            entity.ToView("BCM_FRP_RelatedFunctions_VW");
        }
    }
}