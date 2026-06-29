using Logix.Domain.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.Main
{
    public class SysActivityLogVwConfig : IEntityTypeConfiguration<SysActivityLogVw>
    {
        public void Configure(EntityTypeBuilder<SysActivityLogVw> entity)
        {
            entity.ToView("Sys_ActivityLog_VW");
        }
    }
}
