using Logix.Domain.BCM.Crises;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.Crises
{
    public class BcmCmpImpcatedProcessesByEventVwConfig : IEntityTypeConfiguration<BcmCmpImpcatedProcessesByEventVw>
    {
        public void Configure(EntityTypeBuilder<BcmCmpImpcatedProcessesByEventVw> entity)
        {
            entity.ToView("BCM_CMP_ImpcatedProcessesByEventVw");
        }
    }

}
