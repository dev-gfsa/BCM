using Logix.Domain.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.Main
{
    public class SysUserTrackingConfig : IEntityTypeConfiguration<SysUserTracking>
    {
        public void Configure(EntityTypeBuilder<SysUserTracking> entity)
        {

        }
    }

}
