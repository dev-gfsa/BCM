using Logix.Domain.BCM.FRP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.FRP

{
    public class BcmFrpReuqiredDocumentsVwConfig : IEntityTypeConfiguration<BcmFrpReuqiredDocumentsVw>
    {
        public void Configure(EntityTypeBuilder<BcmFrpReuqiredDocumentsVw> entity)
        {
            entity.ToView("BCM_FRP_ReuqiredDocumentsVw");
        }
    }
}