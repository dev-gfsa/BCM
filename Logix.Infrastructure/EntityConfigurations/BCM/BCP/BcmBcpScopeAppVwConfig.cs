using Logix.Domain.BCM.BCP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.BCP
{
    public class BcmBcpScopeAppVwConfig : IEntityTypeConfiguration<BcmBcpScopeAppVw> //BcmBcpScopeAppVw 
    {
        public void Configure(EntityTypeBuilder<BcmBcpScopeAppVw> entity)
        {
            entity.ToView("BCM_BCP_ScopeAppVw");

        }
    }
}
