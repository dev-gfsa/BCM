using Logix.Domain.BCM.BCP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.BCP
{
    public class BcmBcpScopeProVwConfig : IEntityTypeConfiguration<BcmBcpScopeProVw> //BcmBcpScopeProVw 
    {
        public void Configure(EntityTypeBuilder<BcmBcpScopeProVw> entity)
        {
            entity.ToView("BCM_BCP_ScopeProVw");

        }
    }
}
