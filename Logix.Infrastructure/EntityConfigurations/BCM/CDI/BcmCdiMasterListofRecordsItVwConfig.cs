using Logix.Domain.BCM.CDI;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.CDI
{


    public class BcmCdiMasterListofRecordsItVwConfig : IEntityTypeConfiguration<BcmCdiMasterListofRecordsItVw>
    {
        public void Configure(EntityTypeBuilder<BcmCdiMasterListofRecordsItVw> entity)
        {
            entity.ToView("BCM_CDI_MasterListofRecordsITVw");

        }
    }
}