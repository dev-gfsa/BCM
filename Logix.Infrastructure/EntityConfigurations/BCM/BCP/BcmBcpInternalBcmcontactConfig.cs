using Logix.Domain.BCM.BCP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.BCP
{
    public class BcmBcpInternalBcmcontactConfig : IEntityTypeConfiguration<BcmBcpInternalBcmcontact> //BcmBcpInternalBcmcontact 
    {
        public void Configure(EntityTypeBuilder<BcmBcpInternalBcmcontact> entity)
        {
            entity.HasKey(e => e.Id).HasName("PK__BCM_BCP___3214EC07631DD19E");

            entity.Property(e => e.CreateOn).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");
            entity.Property(e => e.ModifiedOn).HasDefaultValueSql("(getdate())");
        }
    }
}
