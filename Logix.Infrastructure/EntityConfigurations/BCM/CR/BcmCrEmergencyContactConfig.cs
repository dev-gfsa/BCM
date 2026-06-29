using Logix.Domain.BCM.BCM_CR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.CR
{
    public class BcmCrEmergencyContactConfig : IEntityTypeConfiguration<BcmCrEmergencyContact>
    {
        public void Configure(EntityTypeBuilder<BcmCrEmergencyContact> entity)
        {
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getdate())");
        }
    }


}