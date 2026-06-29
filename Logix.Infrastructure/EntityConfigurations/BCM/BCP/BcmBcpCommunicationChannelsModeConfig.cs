using Logix.Domain.BCM.BCP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.BCP
{
    public class BcmBcpCommunicationChannelsModeConfig : IEntityTypeConfiguration<BcmBcpCommunicationChannelsMode> //BcmBcpCommunicationChannelsMode 
    {
        public void Configure(EntityTypeBuilder<BcmBcpCommunicationChannelsMode> entity)
        {
            entity.HasKey(e => e.Id).HasName("PK__BCM_BCP___3214EC0722E46832");

            entity.Property(e => e.CreateOn).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");
            entity.Property(e => e.ModifiedOn).HasDefaultValueSql("(getdate())");
        }
    }
}
