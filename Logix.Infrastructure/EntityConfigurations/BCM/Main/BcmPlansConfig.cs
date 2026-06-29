using Logix.Domain.BCM.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.Main
{
    public class BcmPlansConfig : IEntityTypeConfiguration<BcmPlans> //BcmPlan 
    {
        public void Configure(EntityTypeBuilder<BcmPlans> entity)
        {
            entity.HasKey(e => e.Id).HasName("PK__BCM_Plan__3214EC07FACEDF75");
            entity.Property(e => e.CreateOn).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");
            entity.Property(e => e.ModifiedOn).HasDefaultValueSql("(getdate())");
        }
    }
}
