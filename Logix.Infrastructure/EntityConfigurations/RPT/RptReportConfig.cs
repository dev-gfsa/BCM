using Logix.Domain.RPT;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.RPT
{
    public class RptReportConfig : IEntityTypeConfiguration<RptReport>
    {
        public void Configure(EntityTypeBuilder<RptReport> entity)
        {
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getdate())");

            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");

            entity.Property(e => e.TypeId).HasDefaultValueSql("((1))");
        }
    }
}
