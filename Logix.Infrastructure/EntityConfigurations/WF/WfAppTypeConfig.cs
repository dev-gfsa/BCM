using Logix.Domain.WF;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.WF
{
    public class WfAppTypeConfig : IEntityTypeConfiguration<WfAppType>
    {
        public void Configure(EntityTypeBuilder<WfAppType> entity)
        {
            entity.HasKey(e => e.Id).HasName("PK_GSSR_Applications_Type");

            entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");
        }
    }

}

