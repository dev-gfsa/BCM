using Logix.Domain.BCM.BCM_CR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.CR
{
    public class BcmTeamMembersRoleConfig : IEntityTypeConfiguration<BcmTeamMembersRole>
    {
        public void Configure(EntityTypeBuilder<BcmTeamMembersRole> entity)
        {
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getdate())");
        }
    }
}