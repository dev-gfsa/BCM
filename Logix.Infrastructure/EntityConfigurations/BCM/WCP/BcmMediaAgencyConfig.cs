using Logix.Domain.BCM.WCP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Logix.Infrastructure.EntityConfigurations.BCM.WCP

{
    public class BcmMediaAgencyConfig : IEntityTypeConfiguration<BcmMediaAgency> //BcmMediaAgency
    {
        public void Configure(EntityTypeBuilder<BcmMediaAgency> entity)
        {
            entity.HasKey(e => e.Id).HasName("PK__BCM_Medi__3214EC070566AF56");

            entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");
            entity.Property(e => e.ModifiedOn).HasDefaultValueSql("(getdate())");
        }
    }


}