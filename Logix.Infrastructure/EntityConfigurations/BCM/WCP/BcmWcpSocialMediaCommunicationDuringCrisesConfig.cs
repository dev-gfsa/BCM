using Logix.Domain.BCM.WCP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Logix.Infrastructure.EntityConfigurations.BCM.WCP

{
    public class BcmWcpSocialMediaCommunicationDuringCrisesConfig : IEntityTypeConfiguration<BcmWcpSocialMediaCommunicationDuringCrises> //BcmWcpSocialMediaCommunicationDuringCrises
    {
        public void Configure(EntityTypeBuilder<BcmWcpSocialMediaCommunicationDuringCrises> entity)
        {
            entity.HasKey(e => e.Id).HasName("PK__BCM_WCP___3214EC078FB645FA");

            entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");
            entity.Property(e => e.ModifiedOn).HasDefaultValueSql("(getdate())");
        }
    }


}