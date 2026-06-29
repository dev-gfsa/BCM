using Logix.Domain.BCM.FRP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.FRP

{
    public class BcmFrpRecordsFilesVwConfig : IEntityTypeConfiguration<BcmFrpRecordsFilesVw>
    {
        public void Configure(EntityTypeBuilder<BcmFrpRecordsFilesVw> entity)
        {
            entity.ToView("BCM_FRP_RecordsFilesVw");
        }
    }
}