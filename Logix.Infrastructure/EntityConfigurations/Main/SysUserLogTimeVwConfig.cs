using Logix.Domain.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.Main
{
    public class SysUserLogTimeVwConfig : IEntityTypeConfiguration<SysUserLogTimeVw>
    {
        public void Configure(EntityTypeBuilder<SysUserLogTimeVw> entity)
        {
            entity.ToView("SYS_USER_LogTime_VW");
        }
    }

}
