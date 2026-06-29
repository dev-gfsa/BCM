using Logix.Domain.BCM.BCP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.BCP
{
    public class BcmBcpRelatedExcersiseConfig : IEntityTypeConfiguration<BcmBcpRelatedExcersise> //BcmBcpRelatedExcersise 
    {
        public void Configure(EntityTypeBuilder<BcmBcpRelatedExcersise> entity)
        {
            entity.HasKey(e => e.Id).HasName("PK__BCM_BCP___3214EC071ED6DCEF");

            entity.Property(e => e.CreateOn).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");
            entity.Property(e => e.ModifiedOn).HasDefaultValueSql("(getdate())");
        }
    }
}
