using Logix.Domain.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.Main
{
    public class SysUserTypeConfig : IEntityTypeConfiguration<SysUserType>
    {
        public void Configure(EntityTypeBuilder<SysUserType> entity)
        {

        }
    }
}
