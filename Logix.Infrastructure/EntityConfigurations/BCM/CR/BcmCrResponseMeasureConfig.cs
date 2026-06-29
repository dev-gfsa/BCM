using Logix.Domain.BCM.BCM_CR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.CR
{
    public class BcmCrResponseMeasureConfig : IEntityTypeConfiguration<BcmCrResponseMeasure>
    {
        public void Configure(EntityTypeBuilder<BcmCrResponseMeasure> entity)
        {

            entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getdate())");
        }
    }
}