using Logix.Domain.BCM.FRP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Logix.Infrastructure.EntityConfigurations.BCM.FRP
{
    public class BcmFrpFunctionProcessConfig : IEntityTypeConfiguration<BcmFrpFunctionProcess>
    {
        public void Configure(EntityTypeBuilder<BcmFrpFunctionProcess> entity)
        {
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getdate())");
        }
    }
}