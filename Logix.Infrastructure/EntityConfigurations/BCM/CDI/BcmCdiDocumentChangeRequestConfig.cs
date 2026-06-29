using Logix.Domain.BCM.CDI;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.CDI
{
    public class BcmCdiDocumentChangeRequestConfig : IEntityTypeConfiguration<BcmCdiDocumentChangeRequest>
    {
        public void Configure(EntityTypeBuilder<BcmCdiDocumentChangeRequest> entity)
        {
            entity.Property(e => e.CreateOn).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");
            entity.Property(e => e.ModifiedOn).HasDefaultValueSql("(getdate())");
        }
    }
}