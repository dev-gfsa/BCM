using Logix.Domain.BCM.WCP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Logix.Infrastructure.EntityConfigurations.BCM.WCP

{
    public class BcmWcpExternalCommunicationConfig : IEntityTypeConfiguration<BcmWcpExternalCommunication> // BcmWcpExternalCommunication
    {
        public void Configure(EntityTypeBuilder<BcmWcpExternalCommunication> entity)
        {
            entity.HasKey(e => e.Id).HasName("PK__BCM_WCP___3214EC077894E149");

            entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");
            entity.Property(e => e.ModifiedOn).HasDefaultValueSql("(getdate())");
        }
    }
}