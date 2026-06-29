using Logix.Domain.WA;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.WA
{
    public class WaTemplateMessageValueConfig : IEntityTypeConfiguration<WaTemplateMessageValue>
    {
        public void Configure(EntityTypeBuilder<WaTemplateMessageValue> entity)
        {
            //entity.Property(e => e.SystemId).ValueGeneratedNever();

            entity.Property(e => e.HasDocument).HasDefaultValueSql("((0))");
            entity.Property(e => e.IsActive).HasDefaultValueSql("((0))");
            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");

        }
    }

}
