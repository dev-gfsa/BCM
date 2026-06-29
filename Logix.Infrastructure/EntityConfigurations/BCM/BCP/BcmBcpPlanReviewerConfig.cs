using Logix.Domain.BCM.BCP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.BCP
{
    public class BcmBcpPlanReviewerConfig : IEntityTypeConfiguration<BcmBcpPlanReviewer> //BcpPlanReviewer 
    {
        public void Configure(EntityTypeBuilder<BcmBcpPlanReviewer> entity)
        {
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");
        }
    }
}
