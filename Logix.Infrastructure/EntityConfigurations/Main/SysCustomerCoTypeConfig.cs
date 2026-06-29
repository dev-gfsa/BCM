using Logix.Domain.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.Main
{
    public class SysCustomerCoTypeConfig : IEntityTypeConfiguration<SysCustomerCoType>
    {
        public void Configure(EntityTypeBuilder<SysCustomerCoType> entity)
        {
            entity.Property(e => e.Id).ValueGeneratedNever();
        }
    }
}
