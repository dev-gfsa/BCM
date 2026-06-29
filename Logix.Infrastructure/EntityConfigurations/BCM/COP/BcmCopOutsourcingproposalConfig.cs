using Logix.Domain.BCM.OCP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.COP
{
    public class BcmCopOutsourcingproposalConfig : IEntityTypeConfiguration<BcmCopOutsourcingproposal>
    {
        public void Configure(EntityTypeBuilder<BcmCopOutsourcingproposal> entity)
        {
            entity.HasKey(e => e.Id).HasName("PK__BCM_COP___3214EC07B7475E44");

            entity.Property(e => e.CreateOn).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");
            entity.Property(e => e.ModifiedOn).HasDefaultValueSql("(getdate())");
        }
    }
}
