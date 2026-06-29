using Logix.Domain.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.Main
{
    public class SysPoliciesProcedureConfig : IEntityTypeConfiguration<SysPoliciesProcedure>
    {
        public void Configure(EntityTypeBuilder<SysPoliciesProcedure> entity)
        {
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getdate())");
        }
    }
}
