using Logix.Domain.BCM.BCM_CR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.CR
{
    public class BcmCrImpactsLookUpConfig : IEntityTypeConfiguration<BcmCrImpactsLookUp>
    {
        public void Configure(EntityTypeBuilder<BcmCrImpactsLookUp> entity)
        {
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getdate())");
        }
    }

}