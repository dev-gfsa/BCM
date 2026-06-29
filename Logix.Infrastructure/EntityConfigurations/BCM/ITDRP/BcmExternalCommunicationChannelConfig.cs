using Logix.Domain.BCM.ITDRP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.ITDRP
{
    public class BcmExternalCommunicationChannelConfig : IEntityTypeConfiguration<BcmExternalCommunicationChannel>
    {
        public void Configure(EntityTypeBuilder<BcmExternalCommunicationChannel> entity)
        {
            entity.HasKey(e => e.Id).HasName("PK__BCM_Exte__3214EC073FB6B822");

            entity.Property(e => e.CreateOn).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");
            entity.Property(e => e.ModifiedOn).HasDefaultValueSql("(getdate())");
        }
    }
}
