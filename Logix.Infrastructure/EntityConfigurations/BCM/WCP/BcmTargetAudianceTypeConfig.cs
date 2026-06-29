using Logix.Domain.BCM.WCP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Logix.Infrastructure.EntityConfigurations.BCM.WCP

{
    public class BcmTargetAudianceTypeConfig : IEntityTypeConfiguration<BcmTargetAudianceType> //BcmTargetAudianceType
    {
        public void Configure(EntityTypeBuilder<BcmTargetAudianceType> entity)
        {
            entity.HasKey(e => e.Id).HasName("PK__BCM_Targ__3214EC0743EF99C0");

            entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");
            entity.Property(e => e.ModifiedOn).HasDefaultValueSql("(getdate())");
        }
    }


}