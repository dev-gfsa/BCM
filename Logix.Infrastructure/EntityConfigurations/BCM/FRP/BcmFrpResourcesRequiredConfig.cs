using Logix.Domain.BCM.FRP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.FRP

{
    public class BcmFrpResourcesRequiredConfig : IEntityTypeConfiguration<BcmFrpResourcesRequired>
    {
        public void Configure(EntityTypeBuilder<BcmFrpResourcesRequired> entity)
        {
            entity.HasKey(e => e.Id).HasName("PK__BCM_FRP___3214EC074B9892C5");

            entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");
            entity.Property(e => e.ModifiedOn).HasDefaultValueSql("(getdate())");
        }
    }
}