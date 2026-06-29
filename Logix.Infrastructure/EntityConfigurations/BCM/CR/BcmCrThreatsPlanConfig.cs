using Logix.Domain.BCM.BCM_CR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.CR
{
    public class BcmCrThreatsPlanConfig : IEntityTypeConfiguration<BcmCrThreatsPlan>
    {
        public void Configure(EntityTypeBuilder<BcmCrThreatsPlan> entity)
        {
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getdate())");

        }
    }

}