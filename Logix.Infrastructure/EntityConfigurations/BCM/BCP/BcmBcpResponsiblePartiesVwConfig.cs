using Logix.Domain.BCM.BCP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.BCP
{
    public class BcmBcpResponsiblePartiesVwConfig : IEntityTypeConfiguration<BcmBcpResponsiblePartiesVw> //BcmBcpResponsiblePartiesVw 
    {
        public void Configure(EntityTypeBuilder<BcmBcpResponsiblePartiesVw> entity)
        {
            entity.ToView("BCM_BCP_ResponsiblePartiesVw");
        }
    }
}
