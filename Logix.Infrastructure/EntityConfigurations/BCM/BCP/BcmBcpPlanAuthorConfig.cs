using Logix.Domain.BCM.BCP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.BCP
{
    public class BcmBcpPlanAuthorConfig : IEntityTypeConfiguration<BcmBcpPlanAuthor> //BcpPlanAuthor 
    {
        public void Configure(EntityTypeBuilder<BcmBcpPlanAuthor> entity)
        {
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");
        }
    }
}
