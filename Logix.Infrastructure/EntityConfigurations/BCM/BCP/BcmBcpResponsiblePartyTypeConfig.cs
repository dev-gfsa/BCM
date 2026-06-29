using Logix.Domain.BCM.BCP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.BCP
{
    public class BcmBcpResponsiblePartyTypeConfig : IEntityTypeConfiguration<BcmBcpResponsiblePartyType> //BcpResponsiblePartyType 
    {
        public void Configure(EntityTypeBuilder<BcmBcpResponsiblePartyType> entity)
        {
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");
        }
    }
}
