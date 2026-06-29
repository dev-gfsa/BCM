using Logix.Domain.BCM.Crises;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.Crises
{
    public class BcmCmpImpcatedProcessesByEventConfig : IEntityTypeConfiguration<BcmCmpImpcatedProcessesByEvent>
    {
        public void Configure(EntityTypeBuilder<BcmCmpImpcatedProcessesByEvent> entity)
        {
            entity.Property(e => e.CreatedBy).HasDefaultValueSql("(getdate())");
        }
    }

}
