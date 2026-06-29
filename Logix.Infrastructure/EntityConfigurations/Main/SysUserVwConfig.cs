using Logix.Domain.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.Main
{
    public class SysUserVwConfig : IEntityTypeConfiguration<SysUserVw>
    {
        public void Configure(EntityTypeBuilder<SysUserVw> entity)
        {
            entity.ToView("SYS_USER_VW");
        }
    }

}
