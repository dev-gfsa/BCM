using Logix.Domain.BCM.BIA;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.BIA
{
    public class BcmBiaMMRConfig : IEntityTypeConfiguration<BcmBiaMMR> //BiaMMR 
    {
        public void Configure(EntityTypeBuilder<BcmBiaMMR> entity)
        {
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");
        }
    }
}
