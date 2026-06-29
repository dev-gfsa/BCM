using Logix.Domain.BCM.FRP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.FRP

{
    public class BcmFrpFunctionsContactVwConfig : IEntityTypeConfiguration<BcmFrpFunctionsContactVw>
    {
        public void Configure(EntityTypeBuilder<BcmFrpFunctionsContactVw> entity)
        {
            entity.ToView("BCM_FRP_FunctionsContactVw");
        }
    }
}