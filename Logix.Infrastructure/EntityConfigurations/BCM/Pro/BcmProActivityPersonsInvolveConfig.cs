using Logix.Domain.BCM.Pro;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.Pro
{
    public class BcmProActivityPersonsInvolveConfig : IEntityTypeConfiguration<BcmProActivityPersonsInvolve> //ProActivityPersonsInvolve 
    {
        public void Configure(EntityTypeBuilder<BcmProActivityPersonsInvolve> entity)
        {
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");
        }
    }
}
