using Logix.Domain.BCM.Crises;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Logix.Infrastructure.EntityConfigurations.BCM.Crises
{
    public class BcmCmpCriseEventConfig : IEntityTypeConfiguration<BcmCmpCriseEvent>
    {
        public void Configure(EntityTypeBuilder<BcmCmpCriseEvent> entity)
        {
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getdate())");



        }
    }


}
