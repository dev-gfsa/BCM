using Logix.Domain.BCM.CDI;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.CDI
{

    public class BcmCdiMasterListDocumentsVwConfig : IEntityTypeConfiguration<BcmCdiMasterListDocumentsVw>
    {
        public void Configure(EntityTypeBuilder<BcmCdiMasterListDocumentsVw> entity)
        {
            entity.ToView("BCM_CDI_MasterListDocumentsVw");

        }
    }

}