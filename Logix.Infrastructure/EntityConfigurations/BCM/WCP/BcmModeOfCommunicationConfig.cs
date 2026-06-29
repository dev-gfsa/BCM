using Logix.Domain.BCM.WCP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Logix.Infrastructure.EntityConfigurations.BCM.WCP

{
    public class BcmModeOfCommunicationConfig : IEntityTypeConfiguration<BcmModeOfCommunication> //BcmModeOfCommunication
    {
        public void Configure(EntityTypeBuilder<BcmModeOfCommunication> entity)
        {
            entity.HasKey(e => e.Id).HasName("PK__BCM_Mode__3214EC07F28D8E51");

            entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");
            entity.Property(e => e.ModifiedOn).HasDefaultValueSql("(getdate())");
        }
    }


}