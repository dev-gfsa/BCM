using Logix.Domain.BCM.Framework;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.Framework
{
    public class BcmCommitteeMeetingResolutionConfig : IEntityTypeConfiguration<BcmCommitteeMeetingResolution> //CommitteeMeetingResolution 
    {
        public void Configure(EntityTypeBuilder<BcmCommitteeMeetingResolution> entity)
        {
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");
        }
    }
}
