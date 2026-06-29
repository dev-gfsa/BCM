
using Logix.Domain.BCM.CDI;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.CDI
{
    public class BcmCdiMasterListofRecordsItConfig : IEntityTypeConfiguration<BcmCdiMasterListofRecordsIt>
    {
        public void Configure(EntityTypeBuilder<BcmCdiMasterListofRecordsIt> entity)
        {
            entity.Property(e => e.CreateOn).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");
            entity.Property(e => e.ModifiedOn).HasDefaultValueSql("(getdate())");
        }
    }
}