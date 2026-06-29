using Logix.Domain.BCM.Crises;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Logix.Infrastructure.EntityConfigurations.BCM.Crises
{
    public class BcmCmpWarningandCommunicatioPlanConfig : IEntityTypeConfiguration<BcmCmpWarningandCommunicatioPlan>
    {
        public void Configure(EntityTypeBuilder<BcmCmpWarningandCommunicatioPlan> entity)
        {
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getdate())");

            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");


        }
    }

}
