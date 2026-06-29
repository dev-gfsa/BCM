using Logix.Domain.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.Main
{
    public class SysCustomerTypeConfig : IEntityTypeConfiguration<SysCustomerType>
    {
        public void Configure(EntityTypeBuilder<SysCustomerType> entity)
        {
            entity.Property(e => e.TypeId).ValueGeneratedNever();
        }
    }
}
