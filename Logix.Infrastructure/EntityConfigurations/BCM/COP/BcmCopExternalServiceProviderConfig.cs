using Logix.Domain.BCM.OCP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.COP
{
    public class BcmCopExternalServiceProviderConfig : IEntityTypeConfiguration<BcmCopExternalServiceProvider>
    {
        public void Configure(EntityTypeBuilder<BcmCopExternalServiceProvider> entity)
        {
            entity.HasKey(e => e.Id).HasName("PK__BCM_COP___3214EC07D1B81AA4");

            entity.Property(e => e.CreateOn).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");
            entity.Property(e => e.ModifiedOn).HasDefaultValueSql("(getdate())");
        }
    }
}