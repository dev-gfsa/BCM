using Logix.Domain.RPT;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.RPT
{
    public class RptCustomReportConfig : IEntityTypeConfiguration<RptCustomReport>
    {
        public void Configure(EntityTypeBuilder<RptCustomReport> entity)
        {
            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.Property(e => e.Active).HasDefaultValueSql("((1))");

            entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getdate())");

            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");
        }
    }
}
