using Logix.Domain.BCM.Crises;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.Crises
{
    public class BcmCmpImpcatedEmpByEventVwConfig : IEntityTypeConfiguration<BcmCmpImpcatedEmpByEventVw>
    {
        public void Configure(EntityTypeBuilder<BcmCmpImpcatedEmpByEventVw> entity)
        {
            entity.ToView("BCM_CMP_ImpcatedEmpByEventVw");

        }
    }

}
