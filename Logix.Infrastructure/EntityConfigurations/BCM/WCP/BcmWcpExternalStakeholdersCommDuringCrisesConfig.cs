using Logix.Domain.BCM.WCP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Logix.Infrastructure.EntityConfigurations.BCM.WCP

{
    public class BcmWcpExternalStakeholdersCommDuringCrisesConfig : IEntityTypeConfiguration<BcmWcpExternalStakeholdersCommDuringCrises> //BcmWcpCommMapsFact
    {
        public void Configure(EntityTypeBuilder<BcmWcpExternalStakeholdersCommDuringCrises> entity)
        {
            entity.HasKey(e => e.Id).HasName("PK__BCM_WCP___3214EC07F12A34FF");

            entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");
            entity.Property(e => e.ModifiedOn).HasDefaultValueSql("(getdate())");
        }
    }


}