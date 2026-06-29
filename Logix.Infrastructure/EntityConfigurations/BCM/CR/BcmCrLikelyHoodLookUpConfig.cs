using Logix.Domain.BCM.BCM_CR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.CR
{
    public class BcmCrLikelyHoodLookUpConfig : IEntityTypeConfiguration<BcmCrLikelyHoodLookUp>
    {
        public void Configure(EntityTypeBuilder<BcmCrLikelyHoodLookUp> entity)
        {
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getdate())");
        }
    }
}