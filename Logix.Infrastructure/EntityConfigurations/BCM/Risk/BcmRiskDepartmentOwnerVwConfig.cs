using Logix.Domain.BCM.Risk;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.Risk
{
    public class BcmRiskDepartmentOwnerVwConfig : IEntityTypeConfiguration<BcmRiskDepartmentOwnerVw>
    {
        public void Configure(EntityTypeBuilder<BcmRiskDepartmentOwnerVw> entity)
        {
            entity.ToView("BCM_Risk_DepartmentOwnerVw");

        }
    }
}
