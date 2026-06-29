using Logix.Domain.BCM.CDI;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.CDI
{


    public class BcmCdiEffectedDocumentsWithChangeVwConfig : IEntityTypeConfiguration<BcmCdiEffectedDocumentsWithChangeVw>
    {
        public void Configure(EntityTypeBuilder<BcmCdiEffectedDocumentsWithChangeVw> entity)
        {
            entity.ToView("BCM_CDI_EffectedDocumentsWithChangeVw");

        }
    }
}