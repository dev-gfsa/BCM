using Logix.Domain.BCM.OCP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.COP
{
    public class BcmCopServiceProviderBcpassessmentChecklistConfig : IEntityTypeConfiguration<BcmCopServiceProviderBcpassessmentChecklist>
    {
        public void Configure(EntityTypeBuilder<BcmCopServiceProviderBcpassessmentChecklist> entity)
        {
            entity.HasKey(e => e.Id).HasName("PK__BCM_COP___3214EC071CF0CF7E");

            entity.Property(e => e.CreateOn).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");
            entity.Property(e => e.ModifiedOn).HasDefaultValueSql("(getdate())");
        }
    }
}
