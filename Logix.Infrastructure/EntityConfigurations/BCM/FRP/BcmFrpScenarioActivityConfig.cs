using Logix.Domain.BCM.FRP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.FRP

{
    public class BcmFrpScenarioActivityConfig : IEntityTypeConfiguration<BcmFrpScenarioActivity>
    {
        public void Configure(EntityTypeBuilder<BcmFrpScenarioActivity> entity)
        {
            entity.HasKey(e => e.Id).HasName("PK__BCM_FRP___3214EC070F15A0E8");

            entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");
            entity.Property(e => e.ModifiedOn).HasDefaultValueSql("(getdate())");
        }
    }
}