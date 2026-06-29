using Logix.Domain.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.Main
{
    public class SysActivityLogConfig : IEntityTypeConfiguration<SysActivityLog>
    {
        public void Configure(EntityTypeBuilder<SysActivityLog> entity)
        {

        }
    }
}
