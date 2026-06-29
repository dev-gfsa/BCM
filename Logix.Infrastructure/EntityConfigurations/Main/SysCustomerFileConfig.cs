using Logix.Domain.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.Main
{
    public class SysCustomerFileConfig : IEntityTypeConfiguration<SysCustomerFile>
    {
        public void Configure(EntityTypeBuilder<SysCustomerFile> entity)
        {
            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");
        }
    }


}
