using Logix.Domain.BCM.OCP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.COP
{
    public class BcmCopOutsourcingproposalVwConfig : IEntityTypeConfiguration<BcmCopOutsourcingproposalVw>
    {
        public void Configure(EntityTypeBuilder<BcmCopOutsourcingproposalVw> entity)
        {
            entity.ToView("BCM_COP_OutsourcingproposalVw");
        }
    }
}
