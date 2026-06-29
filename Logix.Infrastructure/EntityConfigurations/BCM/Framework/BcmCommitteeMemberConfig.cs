using Logix.Domain.BCM.Framework;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.Framework
{
    public class BcmCommitteeMemberConfig : IEntityTypeConfiguration<BcmCommitteeMember> //CommitteeMember 
    {
        public void Configure(EntityTypeBuilder<BcmCommitteeMember> entity)
        {
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");
        }
    }
}
