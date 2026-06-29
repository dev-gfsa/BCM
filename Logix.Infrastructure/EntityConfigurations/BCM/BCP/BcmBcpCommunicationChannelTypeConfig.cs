using Logix.Domain.BCM.BCP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.BCP
{
    public class BcmBcpCommunicationChannelTypeConfig : IEntityTypeConfiguration<BcmBcpCommunicationChannelType> //BcpCommunicationChannelType 
    {
        public void Configure(EntityTypeBuilder<BcmBcpCommunicationChannelType> entity)
        {
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");
        }
    }
}
