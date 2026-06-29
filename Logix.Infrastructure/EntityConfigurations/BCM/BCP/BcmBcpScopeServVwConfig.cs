using Logix.Domain.BCM.BCP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.BCP
{
    public class BcmBcpScopeServVwConfig : IEntityTypeConfiguration<BcmBcpScopeServVw> //BcmBcpScopeServVw 
    {
        public void Configure(EntityTypeBuilder<BcmBcpScopeServVw> entity)
        {
            entity.ToView("BCM_BCP_ScopeServVw");

        }
    }
}
