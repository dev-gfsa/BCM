using Logix.Domain.BCM.Framework;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.Framework
{
    public class BcmObjectiveMeasureDepartmentConfig : IEntityTypeConfiguration<BcmObjectiveMeasureDepartment> //ObjectiveMeasureDepartment 
    {
        public void Configure(EntityTypeBuilder<BcmObjectiveMeasureDepartment> entity)
        {
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");
        }
    }
}
