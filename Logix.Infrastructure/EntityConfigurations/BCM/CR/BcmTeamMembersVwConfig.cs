using Logix.Domain.BCM.BCM_CR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.CR
{
    public class BcmTeamMemberVwConfig : IEntityTypeConfiguration<BcmTeamMemberVw>
    {
        public void Configure(EntityTypeBuilder<BcmTeamMemberVw> entity)
        {
            entity.ToView("BCM_TeamMember_VW");

        }
    }
}