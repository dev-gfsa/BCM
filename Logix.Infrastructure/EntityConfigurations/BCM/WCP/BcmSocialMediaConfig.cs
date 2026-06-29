using Logix.Domain.BCM.WCP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Logix.Infrastructure.EntityConfigurations.BCM.WCP

{
    public class BcmSocialMediaConfig : IEntityTypeConfiguration<BcmSocialMedia> //BcmSocialMedia
    {
        public void Configure(EntityTypeBuilder<BcmSocialMedia> entity)
        {
            entity.HasKey(e => e.Id).HasName("PK__BCM_Soci__3214EC079B171C4B");

            entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");
            entity.Property(e => e.ModifiedOn).HasDefaultValueSql("(getdate())");
        }
    }


}