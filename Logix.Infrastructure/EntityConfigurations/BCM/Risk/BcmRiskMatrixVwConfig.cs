using Logix.Domain.BCM.Risk;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.Risk
{
    public class BcmRiskMatrixVwConfig : IEntityTypeConfiguration<BcmRiskMatrixVw>
    {
        public void Configure(EntityTypeBuilder<BcmRiskMatrixVw> entity)
        {
            entity.ToView("Bcm_Risk_MatrixVw");
        }
    }
}
