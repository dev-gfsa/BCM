using Logix.Domain.BCM.BCM_CR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.CR
{
    public class BcmTeamTypeConfig : IEntityTypeConfiguration<BcmTeamType>
    {
        public void Configure(EntityTypeBuilder<BcmTeamType> entity)
        {
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getdate())");
        }
    }
}