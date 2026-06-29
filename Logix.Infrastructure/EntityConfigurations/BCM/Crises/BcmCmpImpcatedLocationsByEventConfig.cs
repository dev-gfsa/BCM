using Logix.Domain.BCM.Crises;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Logix.Infrastructure.EntityConfigurations.BCM.Crises
{
    public class BcmCmpImpcatedLocationsByEventConfig : IEntityTypeConfiguration<BcmCmpImpcatedLocationsByEvent>
    {
        public void Configure(EntityTypeBuilder<BcmCmpImpcatedLocationsByEvent> entity)
        {
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getdate())");

        }
    }

}
