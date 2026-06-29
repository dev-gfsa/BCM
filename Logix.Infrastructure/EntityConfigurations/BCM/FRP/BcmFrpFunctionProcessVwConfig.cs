using Logix.Domain.BCM.FRP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Logix.Infrastructure.EntityConfigurations.BCM.FRP
{
    public class BcmFrpFunctionProcessVwConfig : IEntityTypeConfiguration<BcmFrpFunctionProcessVw>
    {
        public void Configure(EntityTypeBuilder<BcmFrpFunctionProcessVw> entity)
        {
            entity.ToView("BCM_FRP_FunctionProcess_VW");
        }
    }
}