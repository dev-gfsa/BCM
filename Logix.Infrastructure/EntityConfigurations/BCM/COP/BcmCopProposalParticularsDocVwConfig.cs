using Logix.Domain.BCM.COP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.COP
{
    public class BcmCopProposalParticularsDocVwConfig : IEntityTypeConfiguration<BcmCopProposalParticularsDocVw>
    {
        public void Configure(EntityTypeBuilder<BcmCopProposalParticularsDocVw> entity)
        {
            entity.ToView("BCM_COP_ProposalParticularsDocVw");
        }
    }
}